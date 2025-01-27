using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    GameObject[] bosses = new GameObject[3];

    int nowStage = 0;

    void Awake()
    {
        for(int i = 0; i < 3; i++)
        {
            bosses[i] = transform.GetChild(i).gameObject;
        }
    }

    public void PlayerDied()
    {
        bosses[nowStage].SetActive(false);
    }

    public void StageStart1()
    {
        bosses[0].SetActive(true);
        nowStage = 0;
    }

    public void StageStart2()
    {
        bosses[1].SetActive(true);
        nowStage = 1;
    }

    public void StageStart3()
    {
        bosses[2].SetActive(true);
        nowStage = 2;
    }
}
