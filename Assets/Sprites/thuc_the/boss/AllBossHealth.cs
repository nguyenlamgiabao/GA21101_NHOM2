using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AllBossHealth : MonoBehaviour
{
    public float thisBossHealth = 600f;
    public GameObject ObjectToSpawnWhenDead;
    public string DeadAnimation = "Dead";
    private Animator animator;
    private void Start()
    {
        animator = GetComponent<Animator>();
    }
    private void Update()
    {
        Dead();
    }
    void TakeDamage()
    {
        float damageTaken = FindObjectOfType<PlayerAttack>().GetDamage();
        thisBossHealth -= damageTaken;
    }
    void TakeFireBallDamage()
    {
        float FireBallDamageTaken = FindObjectOfType<fireBall>().GetDamage();
        thisBossHealth -= FireBallDamageTaken;
    }
    void Dead()
    {
        if (thisBossHealth <= 0f)
        {
            if (ObjectToSpawnWhenDead != null)
            {
                ObjectToSpawnWhenDead.SetActive(true);
            }
            float waitASec = 1f;
            animator.SetTrigger(DeadAnimation);
            
            if (waitASec > 0f)
            {
                waitASec -= Time.deltaTime;
            }
            if (waitASec <= 0f)
            {
                gameObject.SetActive(false);
            }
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
}
