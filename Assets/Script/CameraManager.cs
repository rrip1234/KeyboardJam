using System.Collections.Generic;
using System.Linq.Expressions;
using DG.Tweening;
using UnityEngine;

public class CameraManager : MonoBehaviour
{
    [SerializeField] Transform player;

    Vector3 targetPos;
    [SerializeField] float lerpT;

    Vector3[] cameraPos = new Vector3[4];

    void FixedUpdate()
    {
        if(player.position.x > 85)
        {
            targetPos = new Vector3(100, 1.5f, -15);
        }
        if(player.position.y < 3)
        {
            targetPos = new Vector3(player.position.x, -1, -15);
        }
        else if(player.position.y < 6)
        {
            targetPos = new Vector3(player.position.x, player.position.y, -15);
        }
        else
        {
            int n = (int)(player.position.x / 20);
            targetPos = new Vector3(n * 20 + (n > 1 ? 15 : 10), 10 + n, -(15 + 3 * n));
        }

        transform.position = Vector3.Lerp(transform.position, targetPos, lerpT);
    }

    public void StageStart()
    {
        transform.DOShakePosition(1.2f, 0.8f * new Vector3(1, 1, 0), 20, 180, false, true, ShakeRandomnessMode.Harmonic);
    }

    public void StageClear()
    {
        transform.DOShakePosition(1, new Vector3(0.5f, 0.5f, 0), 10, 180, false, true, ShakeRandomnessMode.Harmonic);
    }
}
