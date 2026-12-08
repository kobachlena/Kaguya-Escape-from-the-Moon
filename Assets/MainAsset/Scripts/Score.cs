using TMPro;
using UnityEngine;

public class Score : MonoBehaviour
{
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private Transform bestScoreObject;
    [SerializeField] private PlayerMovement player;
    [SerializeField] private GameObject winPanel;
    private int bestScoreValue;

    void Start()
    {
        bestScoreValue = SaveSystem.Instance != null ? SaveSystem.Instance.GetBestScore() : 0;
        scoreText.text = "best:" + bestScoreValue.ToString();
        SetBestScoreOnTheRoad();
        winPanel.SetActive(false);
    }
    
    void Update()
    {
        int currentScore = player.GetDistance();
        if (currentScore == 0)
            return;

        if (currentScore == 384399)
        {
            winPanel.SetActive(true);
            Time.timeScale = 0;
        }

        scoreText.text = "score:" + currentScore.ToString();
    }

    public void CheckBestScore()
    {
        int currentScore = player.GetDistance();

        if (currentScore <= bestScoreValue)
            return;
        
        bestScoreValue = currentScore;
        SetBestScoreUI();
        if (SaveSystem.Instance != null)
            SaveSystem.Instance.SaveBestScore(bestScoreValue);
    }

    public void SetBestScoreUI()
    {
        scoreText.text = "best:" + bestScoreValue.ToString();
    }
    
    public void SetBestScoreOnTheRoad()
    {
        bestScoreObject.gameObject.SetActive(bestScoreValue > 0);
        bestScoreObject.position = new Vector3(bestScoreObject.position.x, bestScoreObject.position.y, bestScoreValue);
    } 
}