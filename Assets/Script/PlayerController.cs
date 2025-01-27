using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public enum PlayerState
{
    Grace,
    Counter,
    Normal
}

public class PlayerController : MonoBehaviour
{
    InputAction moveAction, attackAction;
    Rigidbody2D myBody;
    SpriteRenderer myRenderer;

    Vector2 moveValue;
    bool isGround, isStun, isStarted;
    public int hp, maxHP;

    [SerializeField] float speed, gracePeriod;
    [SerializeField] float chargeSpeed, chargeTime;
    [SerializeField] float reboundSpeed, waveTime;
    PlayerState myState = PlayerState.Normal;

    void Start()
    {
        moveAction = InputSystem.actions.FindAction("Move");
        attackAction = InputSystem.actions.FindAction("Attack");
        myBody = GetComponent<Rigidbody2D>();
        myRenderer = GetComponent<SpriteRenderer>();
    }

    void FixedUpdate()
    {
        moveValue = moveAction.ReadValue<Vector2>();
        if(!isStun)
            myBody.linearVelocity = moveValue.normalized * speed;
    }

    public void Die()
    {
        isStarted = false;
        hp = maxHP;
        myState = PlayerState.Normal;
        transform.position = new Vector3(-8, 1.5f, 0);
    }

    public void StartGame()
    {
        hp = maxHP;
        isStarted = true;
    }

    public void Charge(Direction dir)
    {
        var temp = dir switch
        {
            Direction.R => Vector2.right,
            Direction.L => Vector2.left,
            Direction.U => Vector2.up,
            Direction.D => Vector2.down,
            _ => Vector2.zero,
        };
        
        StartCoroutine(ChargeCoroutine(temp));
    }

    IEnumerator ChargeCoroutine(Vector2 chargeDir)
    {
        float time = chargeTime;
        isStun = true;
        myState = PlayerState.Counter;

        while(time > 0)
        {
            time -= 0.02f;
            myBody.linearVelocity = (Vector3)(chargeDir * chargeSpeed * time / chargeTime);

            yield return new WaitForSeconds(0.02f);
        }

        isStun = false;
        myState = PlayerState.Normal;
    }

    public void Wave(Direction dir)
    {
        var temp = dir switch
        {
            Direction.R => Vector2.left,
            Direction.L => Vector2.right,
            Direction.U => Vector2.down,
            Direction.D => Vector2.up,
            _ => Vector2.zero,
        };

        StartCoroutine(WaveCoroutine(temp));
    }

    IEnumerator WaveCoroutine(Vector2 chargeDir)
    {
        float time = waveTime;
        isStun = true;

        while(time > 0)
        {
            time -= 0.02f;
            myBody.linearVelocity = (Vector3)(chargeDir * reboundSpeed * time / waveTime);

            yield return new WaitForSeconds(0.02f);
        }

        isStun = false;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if(!isStarted) return;
        
        int layer = 1 << other.gameObject.layer;

        if(myState == PlayerState.Normal)
        {
            if((layer & LayerMask.GetMask("Enemy", "EnemyBullet")) > 0)
            {
                myState = PlayerState.Grace;
                FightEventBus.PlayerHitEvnet(other.tag);
            }
        }
        else if(myState == PlayerState.Counter)
        {
            if((layer & LayerMask.GetMask("Enemy")) > 0)
            {
                FightEventBus.EnemyHitEvent(tag);
            }
        }
    }

    
    IEnumerator GracePeriod()
    {
        Color color = myRenderer.color;
        color.a = 0.7f;
        myRenderer.color = color;

        yield return new WaitForSeconds(gracePeriod);

        color.a = 1;
        myRenderer.color = color;
        myState = PlayerState.Normal;
    }

    IEnumerator DieCoroutine()
    {
        yield return new WaitForSeconds(0.5f);

        FightEventBus.PlayerDieEvent();
    }

    public void GetDamage(int damage)
    {
        hp -= damage;
        
        if(hp <= 0)
        {
            StartCoroutine(DieCoroutine());
        }
        else
            StartCoroutine(GracePeriod());

    }

    Dictionary<char, Vector2> dict = new Dictionary<char, Vector2>() {{'7', new Vector2(-1, 1)},
                                                                        {'8', new Vector2(0, 1)},
                                                                        {'9', new Vector2(1, 1)},
                                                                        {'4', new Vector2(-1, 0)},
                                                                        {'6', new Vector2(1, 0)},
                                                                        {'1', new Vector2(-1, -1)},
                                                                        {'2', new Vector2(0, -1)},
                                                                        {'3', new Vector2(1, -1)},};

    public GameObject punchPrefab;

    public void Punch(string code)
    {
        foreach(char c in code)
        {
            if(c == '5') continue;
            Instantiate(punchPrefab, transform.position + 2 * (Vector3)dict[c], Quaternion.Euler(0, 0, 0));
        }
    }
}
