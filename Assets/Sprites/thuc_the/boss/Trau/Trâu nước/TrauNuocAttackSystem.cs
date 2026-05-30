using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrauNuocAttackSystem : MonoBehaviour
{
    public float attackCooldown = 1.5f; // cooldown đòn đánh thường


    [SerializeField] private float skill1Timer = 0f;
    [SerializeField] private float skill2Timer = 0f;
    [SerializeField] private float skill3Timer = 0f;
    [SerializeField] private float attackTimer = 0f;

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

    //skill
    public float WaterBallSpeed;
    public float WaterBlastSpeed;
    public float WindSpeed;
    //
    private Transform Player;

    private Animator anim;

    //
    public CanhBao warningSystem;
    private bool isAttacking;
    void Start()
    {
        warningSystem = FindObjectOfType<CanhBao>();
        Player = GameObject.FindGameObjectWithTag("Player").transform;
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
        if (attackTimer > 0 || isAttacking) return; // đang cooldown hoặc đang đánh thì không làm gì

        if (skill3Timer <= 0)
            StartCoroutine(PrepareSkill(3));
        else if (skill2Timer <= 0)
            StartCoroutine(PrepareSkill(2));
        else if (skill1Timer <= 0)
            StartCoroutine(PrepareSkill(1));
        else if (distanceToPlayer <= 1f &&
                 skill1Timer > 0 && skill2Timer > 0 && skill3Timer > 0)
            NormalAttack();
    }

    IEnumerator PrepareSkill(int skillID)
    {
        isAttacking = true;

        // Hiện cảnh báo ở ngay firePoint
        if (warningSystem != null)
            yield return warningSystem.ShowWarning(transform, new Vector3(0f, 0.5f, 0f));

        // Sau 2 giây mới thi triển skill
        switch (skillID)
        {
            case 1: UseSkill1(); break;
            case 2: UseSkill2(); break;
            case 3: UseSkill3(); break;
        }

        // chờ cooldown tấn công kết thúc trước khi cho phép tấn công tiếp
        yield return new WaitForSeconds(attackCooldown);

        isAttacking = false;
    }
    void UseSkill1()
    {
        anim.SetTrigger("attack1");
        Vector2 dir = (Player.position - firePoint.position).normalized;

        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        GameObject WindSlash = Instantiate(skill1Prefab, firePoint.position, Quaternion.Euler(0, 0, angle));
        Rigidbody2D WindRB = WindSlash.GetComponent<Rigidbody2D>();
        if (WindRB != null)
            WindRB.linearVelocity = dir * WaterBallSpeed;
        skill1Timer = skill1Cooldown;
        attackTimer = attackCooldown;
    }


    void UseSkill2()
    {
        anim.SetTrigger("attack2");
        Vector2 dir = (Player.position - firePoint.position).normalized;

        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        GameObject WATERBALL = Instantiate(skill2Prefab, firePoint.position, Quaternion.Euler(0, 0, angle));
        Rigidbody2D waterBallRB = WATERBALL.GetComponent<Rigidbody2D>();
        if (waterBallRB != null)
            waterBallRB.linearVelocity = dir * WaterBallSpeed;
        skill2Timer = skill2Cooldown;
        attackTimer = attackCooldown;
    }


    void UseSkill3()
    {
        anim.SetTrigger("attack3");
        Vector2 dir = (Player.position - firePoint.position).normalized;

        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        GameObject WaterBlast = Instantiate(skill3Prefab, firePoint.position, firePoint.rotation);
        Rigidbody2D WaterBlastRB = WaterBlast.GetComponent<Rigidbody2D>();
        if (WaterBlastRB != null)
            WaterBlastRB.linearVelocity = dir * WaterBlastSpeed;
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
