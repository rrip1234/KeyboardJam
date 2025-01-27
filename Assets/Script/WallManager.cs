using UnityEngine;

public class WallManager : MonoBehaviour
{
    GameObject[] walls = new GameObject[9];

    int best = 0;

    void Awake()
    {
        for(int i = 0; i < 9; i++)
            walls[i] = transform.GetChild(i).gameObject;
    }

    public void StageClear(int num)
    {
        best = num;
        walls[num - 1].SetActive(false);
        walls[num * 2 + 1].SetActive(false);
        walls[num * 2 + 2].SetActive(false);
    }

    public void StageFail()
    {
        walls[best].SetActive(false);
    }

    public void Stage1Start()
    {
        walls[0].SetActive(true);
    }

    public void Stage2Start()
    {
        walls[1].SetActive(true);
    }

    public void Stage3Start()
    {
        walls[2].SetActive(true);
    }
}
