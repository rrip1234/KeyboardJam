using System.Collections;
using DG.Tweening;
using UnityEngine;

public class MouseBoss : Enemy
{
    [Header("Normal Setting")]
    public int maxHP;
    public float coolTime, mySpeed;

    [Header("Dash Pattern Setting")]
    public float dashCoolTime;
    public float dashSpeed;

    [Header("Click Pattern Setting")]
    public float clickCoolTime;
    public float clickCount;

    [Header("laser Pattern Setting")]
    public float laserDelay;

    bool isCasting = false;

    void Awake()
    {
        number = 1;
        myRenderer = GetComponent<SpriteRenderer>();
        mainaCamera = Camera.main.gameObject;
        cursor = transform.GetChild(0).gameObject;
        click = transform.GetChild(1).gameObject;
    }

    void OnEnable()
    {
        hp = maxHP;
        isGrace = false;
        isStarted = true;
        StartCoroutine(Pattern());
    }
    
    Vector3 tempVec;
    Quaternion rot;
    GameObject mainaCamera;
    GameObject cursor, click;

    void FixedUpdate()
    {
        if(!isCasting && isStarted)
        {
            tempVec = new Vector3(30, 11, 0) - transform.position;
            rot = Quaternion.Euler(0, 0, Mathf.Atan2(tempVec.y, tempVec.x) * Mathf.Rad2Deg - 90 + (tempVec.magnitude > 3 ? -5 : 5));
            transform.rotation = Quaternion.Lerp(transform.rotation, rot, 0.1f);
            transform.position += transform.rotation * Vector2.right * mySpeed * 0.02f;
        }
    }

    IEnumerator Pattern()
    {
        while(isStarted)
        {
            yield return new WaitForSeconds(coolTime);

            if(!isStarted) yield break;

            isCasting = true;

            int n = Random.Range(0, hp < maxHP / 2 ? 3 : 2);
            if(n == 0)
            {
                yield return DashPattern();
            }
            else if(n == 1)
            {
                yield return ClickPattern();
            }
            else
            {

            }

            isCasting = false;
        }
    }

    IEnumerator DashPattern()
    {
        Vector3 target = player.position;
        Vector3 vec = target - transform.position;
        Vector3 rot = new Vector3(0, 0, Mathf.Atan2(vec.y, vec.x) * Mathf.Rad2Deg);

        Tween tween = transform.DORotate(rot, 0.4f, RotateMode.Fast).SetEase(Ease.OutSine);

        yield return tween.WaitForCompletion();

        yield return new WaitForSeconds(dashCoolTime);

        transform.DOMove(target, vec.magnitude / dashSpeed).SetEase(Ease.OutCubic);
    }

    IEnumerator ClickPattern()
    {
        cursor.transform.localPosition = Vector2.zero;
        Vector2 targetPos;

        for(int i = 0; i < clickCount; i++)
        {
            targetPos = player.position + new Vector3(Random.Range(-0.5f, 0.5f), Random.Range(-0.5f, 0.5f), 0);

            cursor.SetActive(true);

            cursor.transform.DOMove(targetPos, 0.1f).SetEase(Ease.OutQuad);

            yield return new WaitForSeconds(clickCoolTime);

            click.transform.position = targetPos;
            click.SetActive(true);
            mainaCamera.transform.position += new Vector3(0, 0, 0.3f);

            yield return new WaitForSeconds(0.05f);

            click.SetActive(false);
            mainaCamera.transform.position -= new Vector3(0, 0, 0.3f);
        }

        cursor.transform.DOLocalMove(Vector2.zero, 0.1f).SetEase(Ease.OutQuad);
        cursor.SetActive(false);
    }
}
