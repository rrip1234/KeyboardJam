using System.Collections;
using DG.Tweening;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public int number, hp;
    public float graceTime;
    public Vector2 startPos;

    protected bool isGrace, isStarted = false;
    protected SpriteRenderer myRenderer;
    public Transform player;

    public void PlayerDied()
    {
        transform.localPosition = startPos;
        transform.rotation = Quaternion.Euler(0, 0, 0);
    }

    public void Die()
    {
        isStarted = false;
        StartCoroutine(DieCoroutine());
    }

    IEnumerator DieCoroutine()
    {
        var tween = transform.DOMove(transform.position + new Vector3(0, -20, 0), 2).SetEase(Ease.InQuad);

        yield return tween.WaitForCompletion();

        gameObject.SetActive(false);
    }

    public void HPChange()
    {
        hp -= 1;
        if(hp <= 0)
        {
            FightEventBus.EnemyDieEvent(number);
        }
        else
        {
            StartCoroutine(GracePeriod());
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if(((1 << other.gameObject.layer) & LayerMask.GetMask("PlayerBullet")) > 0 && !isGrace)
        {
            isGrace = true;
            FightEventBus.EnemyHitEvent(other.tag);
        }
    }

    IEnumerator GracePeriod()
    {
        Color color = myRenderer.color;
        color.a = 0.7f;
        myRenderer.color = color;

        yield return new WaitForSeconds(graceTime);
        
        color.a = 1;
        myRenderer.color = color;

        isGrace = false;
    }
}
