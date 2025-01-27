using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;

public class GameManager : MonoBehaviour
{
    public UnityEvent[] readyLevel = new UnityEvent[3], level = new UnityEvent[3];
    public Transform player;

    public int levelNum = 0;
    bool isStarted = false;

    void Update()
    {
        if(!isStarted && player.position.y > 6 && player.position.x > levelNum * 20 + 5)
        {
            isStarted = true;
            StartCoroutine(StartStage());
        }
    }

    IEnumerator StartStage()
    {
        yield return new WaitForSeconds(2);

        level[levelNum]?.Invoke();
    }

    public void FailStage()
    {
        isStarted = false;
    }

    public void EndStage(int num)
    {
        isStarted = false;
        levelNum = num;
    }
}
