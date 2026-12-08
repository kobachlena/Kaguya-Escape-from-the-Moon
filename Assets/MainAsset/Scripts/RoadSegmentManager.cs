using System.Collections.Generic;
using UnityEngine;
using System;

public class RoadSegmentManager : MonoBehaviour, IRestartable
{
    [SerializeField] private GameObject[] roadPSegmentsPrefabs;
    [SerializeField] private PlayerMovement player;
    [SerializeField] private Transform startPoint;
    
    List<GameObject> availableRoadSegments;
    List<GameObject> spawnedRoadSegments;
    [SerializeField] private int maxSpawnedSegments;
    [SerializeField] private float roadLength = 100;

    public event Action<Transform> RoadReplaced; 
    public static RoadSegmentManager Instance { get; private set; }
    
    private void Awake()
    {
        availableRoadSegments = new List<GameObject>();
        spawnedRoadSegments = new List<GameObject>();

        if (Instance != null && Instance != this)
        {
            Destroy(Instance);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        availableRoadSegments.Clear();
        for (int i = 0; i < roadPSegmentsPrefabs.Length; i++)
        {
            GameObject roadPSegment = Instantiate(roadPSegmentsPrefabs[i]);
            roadPSegment.transform.SetParent(gameObject.transform);
            availableRoadSegments.Add(roadPSegment);
            roadPSegment.SetActive(false);
        }

        SpawnTheRoad();
    }
    
    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
    
    private void MoveRoadToTheEnd()
    {
        GameObject roadAtTheStart = spawnedRoadSegments[0]; 
        if (player.transform.position.z <= roadAtTheStart.transform.position.z + roadLength * 1.5)
            return;
        
        roadAtTheStart.SetActive(false);
        availableRoadSegments.Add(spawnedRoadSegments[0]);
        spawnedRoadSegments.RemoveAt(0);


        int randomIndex = UnityEngine.Random.Range(0, availableRoadSegments.Count);
        Vector3 lastSpawnedRoadPosition = spawnedRoadSegments[^1].transform.position;
        
        availableRoadSegments[randomIndex].transform.position = new Vector3(lastSpawnedRoadPosition.x, lastSpawnedRoadPosition.y, lastSpawnedRoadPosition.z + roadLength);
        availableRoadSegments[randomIndex].SetActive(true);
        RoadReplaced?.Invoke(availableRoadSegments[randomIndex].transform);
        spawnedRoadSegments.Add(availableRoadSegments[randomIndex]);
        availableRoadSegments.RemoveAt(randomIndex);
    }

    private void Update()
    {
        MoveRoadToTheEnd();
    }
    
    public void Restart()
    {
        for (int i = 0; i < spawnedRoadSegments.Count; i++)
        {
            availableRoadSegments.Add(spawnedRoadSegments[i]);
            spawnedRoadSegments[i].SetActive(false);
        }
        spawnedRoadSegments.Clear();
        SpawnTheRoad();
    }


    private void SpawnTheRoad()
    {
        for (int i = 0; i < maxSpawnedSegments; i++)
        {
            int randomIndex = UnityEngine.Random.Range(0, availableRoadSegments.Count);
            GameObject roadSegment = availableRoadSegments[randomIndex];
            spawnedRoadSegments.Add(roadSegment);
            
            if (i == 0)
                roadSegment.transform.position = startPoint.position;
            else
                roadSegment.transform.position = new Vector3(spawnedRoadSegments[i - 1].transform.position.x, spawnedRoadSegments[i - 1].transform.position.y, spawnedRoadSegments[i - 1].transform.position.z + roadLength);
            
            roadSegment.SetActive(true);
            availableRoadSegments.RemoveAt(randomIndex);
        }
    }
}
