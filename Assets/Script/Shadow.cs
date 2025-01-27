using System.Collections;
using DG.Tweening;
using UnityEngine;

public class Shadow : MonoBehaviour
{
    public Transform player;
    public GameObject boom;

    SpriteRenderer myRenderer, boomRen;

    void Awake()
    {
        myRenderer = GetComponent<SpriteRenderer>();
        boomRen = boom.GetComponent<SpriteRenderer>();
    }

    void OnEnable()
    {
        boom.transform.localPosition = new Vector3(0, 10, 0);
    }

    public void ShowShadow(float time)
    {
        transform.position = player.position;
        StartCoroutine(Show(time));
    }

    IEnumerator Show(float time)
    {
        float t = 0;
        Color color = myRenderer.color;

        while(t < time)
        {
            t += 0.02f;

            transform.localScale = new Vector2(4, 4) * t / time;

            color.a = t / time * 0.8f;
            myRenderer.color = color;

            yield return new WaitForSeconds(0.02f);
        }

        transform.localScale = new Vector2(6, 6);
        color.a = 0;
        myRenderer.color = color;

        StartCoroutine(Boom());
    }

    IEnumerator Boom()
    {
        float t = 0.5f;
        Color color = boomRen.color;
        boom.transform.position = transform.position;

        while(t > 0)
        {
            t -= 0.02f;

            color.a = t;
            boomRen.color = color;

            yield return new WaitForSeconds(0.02f);
        }

        color.a = 0;
        boomRen.color = color;
        boom.transform.position = new Vector3(10, 20, 0);
    }
}
