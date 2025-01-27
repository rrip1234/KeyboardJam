using System.Collections;
using UnityEngine;
using DG.Tweening;

public class Targeting : MonoBehaviour
{
    public Transform player;
    bool isTargeting = false;

    SpriteRenderer myRenderer;

    void Awake()
    {
        myRenderer = GetComponent<SpriteRenderer>();
    }

    public void StartTargeting(float time)
    {
        isTargeting = true;

        transform.DOScale(new Vector2(2, 2), 0.1f);
        myRenderer.DOFade(1, 0.1f);

        StartCoroutine(TargetingCoroutine());
        StartCoroutine(Count(time));
    }

    IEnumerator TargetingCoroutine()
    {
        while(isTargeting)
        {
            transform.position = player.position;
            yield return null;
        }

        transform.DOScale(new Vector2(3, 3), 0.1f);
        myRenderer.DOFade(0, 0.1f);
    }

    IEnumerator Count(float time)
    {
        yield return new WaitForSeconds(time);

        isTargeting = false;
    }
}
