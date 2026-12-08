using UnityEngine;
using  System.Collections;
using UnityEngine.Splines.ExtrusionShapes;


public class StarTrigger : MonoBehaviour
{
    [SerializeField] private GameObject StarVisual; 
    [SerializeField] private int starCost = 1;
    private GameManager gameManager;
    private RoadSegmentManager roadSegmentManager;
    private bool isPicked;
    
    
    private void Start()
    {
        gameManager = GameManager.Instance;
        roadSegmentManager = RoadSegmentManager.Instance;
        gameManager.RestartAction += Restart;
        roadSegmentManager.RoadReplaced += OnRoadReplaced;
        isPicked = false;
    }
    
    void OnDestroy()
    {
        gameManager.RestartAction -= Restart;
        roadSegmentManager.RoadReplaced -= OnRoadReplaced;
    }
    
    
    void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player" && !isPicked )
        {
            isPicked = true; 
            StarVisual.SetActive(false);
            other.GetComponent<PlayerMovement>().StarPickedUp(starCost);
            GetComponent<Collider>().enabled = false;
        }
    }

    void OnRoadReplaced(Transform replacedRoad)
    {
        if(transform.IsChildOf(replacedRoad))
            ResetStar();
    }
    
    void ResetStar()
    {
        StarVisual.SetActive(true);
        isPicked = false; 
        GetComponent<Collider>().enabled = true;
    }
    
    
    void Restart()
    {
        ResetStar();
    }
    
}
