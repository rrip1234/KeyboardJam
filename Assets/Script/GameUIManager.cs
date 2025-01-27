using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class GameUIManager : MonoBehaviour
{
    GameObject playreHPBar, enemyHPBar;
    Slider playerHP, enemyHP;

    public PlayerController p;
    public TankBoss e1;
    public MouseBoss e2;

    void Awake()
    {
        playreHPBar = transform.GetChild(1).gameObject;
        enemyHPBar = transform.GetChild(0).gameObject;

        playerHP = playreHPBar.GetComponent<Slider>();
        enemyHP = enemyHPBar.GetComponent<Slider>();
    }

    public void R1()
    {
        playerHP.maxValue = p.maxHP;
        playerHP.value = p.maxHP;

        enemyHP.maxValue = e1.maxHP;
        enemyHP.value = e1.maxHP;

        enemyHPBar.SetActive(true);
        playreHPBar.SetActive(true);
    }

    public void R2()
    {
        playerHP.maxValue = p.maxHP;
        playerHP.value = p.maxHP;

        enemyHP.maxValue = e2.maxHP;
        enemyHP.value = e2.maxHP;

        enemyHPBar.SetActive(true);
        playreHPBar.SetActive(true);
    }

    public void PlayerHit(int damage)
    {
        playerHP.value = Mathf.Max(0, playerHP.value - damage);
    }

    public void EnemyHit()
    {
        enemyHP.value -= 1;
    }

    public void StageEnd(int num)
    {
        playreHPBar.SetActive(false);
        enemyHPBar.SetActive(false);
    }

    public void StageEnd2()
    {
        playreHPBar.SetActive(false);
        enemyHPBar.SetActive(false);
    }
}
