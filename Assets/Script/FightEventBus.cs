using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class FightEventBus : MonoBehaviour
{
    static UnityEvent<int> onPlayerHit = new UnityEvent<int>(), onEnemyDie = new UnityEvent<int>();
    static UnityEvent onEnemyHit = new UnityEvent(), onPlayerDie = new UnityEvent();
    static Dictionary<string, int> damage = new Dictionary<string, int>();

    public UnityEvent<int> _onPlayerHit = new UnityEvent<int>(), _onEnemyDie = new UnityEvent<int>();
    public UnityEvent _onEnemyHit = new UnityEvent(), _onPlayerDie = new UnityEvent();
    public List<string> damageTag = new List<string>();
    public List<int> damageVal = new List<int>();
    
    void Start()
    {
        onEnemyDie = _onEnemyDie;
        onEnemyHit = _onEnemyHit;
        onPlayerDie = _onPlayerDie;
        onPlayerHit = _onPlayerHit;
        for(int i = 0; i < damageTag.Count; i++)
            damage[damageTag[i]] = damageVal[i];
    }

    public static void EnemyHitEvent(string tag)
    {
        onEnemyHit?.Invoke();
    }

    public static void PlayerHitEvnet(string tag)
    {
        onPlayerHit?.Invoke(damage[tag]);
    }

    public static void EnemyDieEvent(int num)
    {
        onEnemyDie?.Invoke(num);
    }

    public static void PlayerDieEvent()
    {
        onPlayerDie?.Invoke();
    }
}
