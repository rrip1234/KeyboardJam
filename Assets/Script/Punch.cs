using System.Collections;
using DG.Tweening;
using UnityEngine;

public class Punch : MonoBehaviour
{
    public GameObject aa;
    public SpriteRenderer aaren, myRen;

    void Awake()
    {
        myRen = GetComponent<SpriteRenderer>();
    }

    public void OnEnable()
    {
        StartCoroutine(AHAAHAH());        
    }

    IEnumerator AHAAHAH()
    {
        transform.localScale = new Vector2(4, 4);
        var color = aaren.color;
        color.a = 0;
        aaren.color = color;

        var seq = DOTween.Sequence();

        seq.Append(transform.DOScale(new Vector2(2f, 2f), 0.1f))
           .Append(aaren.DOFade(1, 0))
           .Append(aaren.DOFade(0, 0.5f))
           .Join(myRen.DOFade(0, 0.5f));
        
        yield return seq.WaitForCompletion();

        Destroy(gameObject);
    }
}
