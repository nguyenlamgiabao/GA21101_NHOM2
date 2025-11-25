using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class bossMap1_Health : MonoBehaviour
{
    public float bossMap1Health = 600f;
    public GameObject ObjectToSpawnWhenDead;
    private bool isDead = false;
    private int deadTime = 0;
    Animator animator;

    private float maxHealth;

    public Image HealthBar;

    private float FillAmountRising = 0f;
    private void Start()
    {
        animator = GetComponent<Animator>();
        maxHealth = bossMap1Health;
    }
    private void Update()
    {
        if (FillAmountRising < 1f)
        {
            FillAmountRising += Time.deltaTime;
            if (FillAmountRising > 1f)
            {
                FillAmountRising = 1f;
            }
            HealthBar.fillAmount = FillAmountRising;
        }
        Dead();
    }
    void TakeDamage()
    {
        float damageTaken = FindObjectOfType<PlayerAttack>().GetDamage();
        bossMap1Health -= damageTaken;
        SetAmountFill();
    }
    void TakeFireBallDamage()
    {
        float FireBallDamageTaken = FindObjectOfType<fireBall>().GetDamage();
        bossMap1Health -= FireBallDamageTaken;
        SetAmountFill();
    }
    void SetAmountFill()
    {
        if (HealthBar != null && FillAmountRising >= 1f)
        {
            HealthBar.fillAmount = bossMap1Health / maxHealth;
        }
    }
    void Dead()
    {
        if (bossMap1Health <= 0f && !isDead)
        {
            isDead = true;
            if (ObjectToSpawnWhenDead != null) 
            {
                ObjectToSpawnWhenDead.SetActive(true);
            }
            SpawnCoins();
            animator.SetBool("dead", true);
            Destroy(gameObject, 1.01f);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("SwordBox"))
        {
            TakeDamage();
        }
        if (collision.gameObject.CompareTag("fireball"))
        {
            TakeFireBallDamage();
        }
    }
    public bool GetDeadStatus()
    {
        return isDead;
    }
    public void SpawnCoins()
    {
        GetComponent<SpawnCoin>().SpawnCoins(transform.position, 179);
    }
}
