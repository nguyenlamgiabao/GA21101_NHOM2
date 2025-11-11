using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrauNuocAttackSystem : MonoBehaviour
{
    public float attackCooldown = 1.5f; // cooldown đòn đánh thường


    private float skill1Timer = 0f;
    private float skill2Timer = 0f;
    private float skill3Timer = 0f;
    private float attackTimer = 0f;

    public Transform firePoint;
    //cd
    public float skill3Cooldown;
    public float skill1Cooldown;
    public float skill2Cooldown;

    //prefabs
    public GameObject skill1Prefab;
    public GameObject skill2Prefab;
    public GameObject skill3Prefab;

    //damage
    public float AttackDamage;
    public float Attack1Damage = 59f;
    public float Attack2Damage = 37f;

    private Animator anim;


    void Start()
    {
        anim = GetComponent<Animator>();
    }


    void Update()
    {
        // giảm cooldown theo thời gian
        skill1Timer -= Time.deltaTime;
        skill2Timer -= Time.deltaTime;
        skill3Timer -= Time.deltaTime;
        attackTimer -= Time.deltaTime;
    }


    public void HandleAttack(float distanceToPlayer)
    {
        if (attackTimer > 0) return; // nếu đang hồi thì không tấn công


        // Ưu tiên skill theo khoảng cách
        if (distanceToPlayer > 5f && skill1Timer <= 0)
        {

            UseSkill1();
        }
        else if (distanceToPlayer > 4f && skill2Timer <= 0)
        {
            UseSkill2();
        }
        else if (distanceToPlayer <= 2f && skill3Timer <= 0)
        {
            UseSkill3();
        }
        else
        {
            NormalAttack();
        }
    }


    void UseSkill1()
    {
        anim.SetTrigger("Skill1");
        Instantiate(skill1Prefab, firePoint.position, firePoint.rotation);
        skill1Timer = skill1Cooldown;
        attackTimer = attackCooldown;
    }


    void UseSkill2()
    {
        anim.SetTrigger("Skill2");
        Instantiate(skill2Prefab, firePoint.position, firePoint.rotation);
        skill2Timer = skill2Cooldown;
        attackTimer = attackCooldown;
    }


    void UseSkill3()
    {
        anim.SetTrigger("Skill3");
        Instantiate(skill3Prefab, firePoint.position, firePoint.rotation);
        skill3Timer = skill3Cooldown;
        attackTimer = attackCooldown;
    }


    void NormalAttack()
    {
        int ramdomNumer = Random.Range(1, 3);
        if (ramdomNumer == 1)
        {
            anim.SetTrigger("attack1");
            attackTimer = attackCooldown;
            AttackDamage = Attack1Damage;
        }
        else if (ramdomNumer == 2)
        {
            anim.SetTrigger("attack3");
            attackTimer = attackCooldown;
            AttackDamage = Attack2Damage;
        }
    }
    public float GetNormalDamage()
    {
        return AttackDamage;
    }
}
