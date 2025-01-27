using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;

public class TankBoss : Enemy
{
    [Header("Normal Setting")]
    public int maxHP;

    [Header("Prefab Setting")]
    public GameObject bulletPrefab;

    [Header("Bullet Pattern Setting")]
    public float coolTime;
    public float bulletVelocity;

    [Header("Bomb Pattern Setting")]
    public float bombDelay;
    public float bombFallingTime, bombHP;

    bool isCasting = false;

    void Awake()
    {
        number = 1;
        myRenderer = GetComponent<SpriteRenderer>();
        camera = Camera.main.gameObject;
    }

    void OnEnable()
    {
        hp = maxHP;
        isStarted = true;
        StartCoroutine(BulletPattern());
    }
    

    Vector3 tempVec;
    Quaternion rot;
    GameObject camera;

    void FixedUpdate()
    {
        if(!isCasting)
        {
            tempVec = player.position - transform.position;
            rot = Quaternion.Euler(0, 0, Mathf.Atan2(tempVec.y, tempVec.x) * Mathf.Rad2Deg);
            transform.rotation = Quaternion.Lerp(transform.rotation, rot, 0.5f);
        }
    }

    public UnityEvent<float> aim, shoot;
    GameObject tempObj;

    int cnt = 0;

    IEnumerator BulletPattern()
    {
        while(isStarted)
        {
            yield return new WaitForSeconds(coolTime);
            
            if(!isStarted) yield break;

            if(hp < bombHP)
            {
                cnt = (cnt + 1) % 16;
                if(cnt == 1)
                    StartCoroutine(BombPattern());
            }
            if(!isCasting)
            {
                tempObj = Instantiate(bulletPrefab, transform.position + transform.rotation * Vector2.right * 0.7f, transform.rotation);

                tempObj.GetComponent<Bullet>().mySpeed = bulletVelocity;
                camera.transform.position += transform.rotation * Vector2.right * 0.2f;

                tempObj.transform.rotation = transform.rotation;
            }
        }
    }

    IEnumerator BombPattern()
    {
        isCasting = true;
        
        aim?.Invoke(bombDelay);

        yield return new WaitForSeconds(bombDelay);

        shoot?.Invoke(bombFallingTime);

        yield return new WaitForSeconds(bombFallingTime + 0.1f);

        camera.transform.DOShakePosition(1.5f, new Vector3(1, 1, 0), 20, 90, false, true, ShakeRandomnessMode.Harmonic);

        isCasting = false;
    }
}
