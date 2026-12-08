using UnityEngine;

public class Tutorial : MonoBehaviour
{
    [SerializeField] private GameObject[] tutorialIMGS;
    private int currentIndex = 0;

    void Start()
    {
        currentIndex = 0;
        SetIMG(currentIndex);
    }

    public void Left()
    {
        currentIndex--;
        if(currentIndex < 0)
            currentIndex = tutorialIMGS.Length - 1;
        SetIMG(currentIndex);
    }

    public void Right()
    {
        currentIndex++;
        if (currentIndex >= tutorialIMGS.Length)
            currentIndex = 0;
        SetIMG(currentIndex);
    }

    private void SetIMG(int index)
    {
        for (int i = 0; i < tutorialIMGS.Length; i++)
        {
            tutorialIMGS[i].SetActive(i == index);
        }
    }
}
