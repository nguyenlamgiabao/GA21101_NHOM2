using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class bossMapController : MonoBehaviour
{
    public float moveSpeed = 3f;
    public float attackRange = 1.5f;
    public float attackCooldown = 2f;
    public float stunDuration = 1f;

    private Transform player;
    private Rigidbody2D rb;
    private Animator anim;

    public float attackTimer = 0f;
    public float stunTimer = 0f;
    private bool isStunned = false;
    private bool isAttacking = false;
    private bool isRight;

    //sound
    public AudioSource AudioSource;
    public AudioClip SwordSound;


    //fireBall
    public GameObject fireBallPrefab;
    public Transform firePoint;
    public float fireBallSpeed;
    public float fireBallTimer;
    public float fireBallInterval;

    // báo trước khi bắn 
    public GameObject warningSignPrefab; // prefab dấu chấm than (!)
    public float preShootDelay = 1.5f; // thời gian boss dừng trước khi bắn
    private bool isPreparingShoot = false; // kiểm tra đang chuẩn bị bắn không

    //sound
    public AudioClip footStep;
    public AudioClip KeoKiem;
    public AudioClip DeadSound;

    public ScreenShake ScreenShake;
    void Start()
    {
        AudioSource = GetComponent<AudioSource>();
        player = GameObject.FindGameObjectWithTag("Player").transform;
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        if (player == null || GetComponent<bossMap1_Health>().GetDeadStatus()) return;

        if (!isPreparingShoot && !isStunned)
        {
            if (fireBallTimer <= 0)
            {
                StartCoroutine(PrepareAndShoot());
                fireBallTimer = fireBallInterval;
            }
        }

        if (fireBallTimer > 0)
            fireBallTimer -= Time.deltaTime;

        Vector2 dir = (player.position - transform.position).normalized;

        if (isStunned)
        {
            stunTimer -= Time.deltaTime;
            if (stunTimer <= 0)
                isStunned = false;
            return;
        }

        float distance = Vector2.Distance(transform.position, player.position);
        attackTimer -= Time.deltaTime;

        if (distance <= attackRange)
        {
            if (attackTimer <= 0)
                Attack();
            else
            {
                rb.linearVelocity = Vector2.zero;
                anim.SetBool("isRun", false);
            }
        }
        else
        {
            MoveTowardPlayer();
        }
    }

    void MoveTowardPlayer()
    {
        if (isAttacking) return;

        Vector2 dir = (player.position - transform.position).normalized;
        rb.linearVelocity = new Vector2(dir.x * moveSpeed, rb.linearVelocity.y);

        // Lật mặt boss theo hướng di chuyển
        if (dir.x > 0f && isRight)
        {
            isRight = false;
            flip();
        }
        else if (dir.x < 0f && !isRight)
        {
            isRight = true;
            flip();
        }

            anim.SetBool("isRun", true);
    }

    void flip()
    {
        Vector3 lo = transform.localScale;
        lo.x *= -1;
        transform.localScale = lo;
    }
    void Attack()
    {
        isAttacking = true;
        rb.linearVelocity = Vector2.zero;
        anim.SetTrigger("bonk");

        // Reset thời gian giữa các đòn đánh
        attackTimer = attackCooldown;

        // Sau khi đánh thì boss bị stun
        isStunned = true;
        stunTimer = stunDuration;
        
        isAttacking = false;
    }

    // Gọi hàm này khi boss bị player đánh 
    public void OnHitByPlayer()
    {
        if (isStunned)
        {
            // Hủy stun liền để boss di chuyển tiếp
            isStunned = false;
            stunTimer = 0;
            
        }
    }
    public void StunForSeconds(float time)
    {
        isStunned = true;
        stunTimer = time;
        
        rb.linearVelocity = Vector2.zero;
    }
    public void PlaySwordSound()
    {
        AudioSource.PlayOneShot(SwordSound);
    }

    void ShootFireBall()
    {
        if (fireBallPrefab == null || firePoint == null || player == null) return;


        Vector2 dir = (player.position - firePoint.position).normalized;

        // Tính góc theo hướng bắn (radians -> degrees)
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

        GameObject ball = Instantiate(fireBallPrefab, firePoint.position, Quaternion.Euler(0, 0, angle));
        Rigidbody2D rbBall = ball.GetComponent<Rigidbody2D>();

        if (rbBall != null)
            rbBall.linearVelocity = dir * fireBallSpeed;

    }
    IEnumerator PrepareAndShoot()
    {
        isPreparingShoot = true;
        rb.linearVelocity = Vector2.zero;
        anim.SetBool("isRun", false);
        anim.SetBool("idle", true); // nếu có animation idle

        // Hiện dấu chấm than (!)
        if (warningSignPrefab != null)
        {
            GameObject sign = Instantiate(warningSignPrefab, transform.position + new Vector3(0, 1.5f, 0), Quaternion.identity);
            sign.transform.SetParent(transform); // để nó đi theo boss
            sign.transform.localScale *= 3;
            Destroy(sign, preShootDelay); // tự xóa sau khi hết thời gian cảnh báo
        }

        yield return new WaitForSeconds(preShootDelay);

        ShootFireBall();
        isPreparingShoot = false;
    }
    public void PlayFootSound()
    {
        FindObjectOfType<Audio_Management>().Play_VFX_Sound(footStep, 1f);
    }
    public void PlayPullSwordSound()
    {
        FindObjectOfType<Audio_Management>().Play_VFX_Sound(KeoKiem, 1f);
    }
    public void PlayDeadSound()
    {
        FindObjectOfType<Audio_Management>().Play_VFX_Sound(DeadSound, 1f);
    }
    public void PlayScreenShake()
    {
        ScreenShake.Instance.Shake();
    }
}
