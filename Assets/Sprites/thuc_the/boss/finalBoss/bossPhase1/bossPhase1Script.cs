using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class bossPhase1Script : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public Animator anim;
    public Rigidbody2D rb;

    [Header("Stats")]
    public float moveSpeed = 2f;
    public float attackRange = 1.5f;
    public float dashSpeed = 8f;
    public float dashTime = 0.2f;
    public float dashCooldown = 2f;

    private float lastDashTime;
    private bool isDashing = false;
    private float dashTimer = 0f;

    private enum State { Idle, Run, Attack, Dash }
    private State state = State.Idle;

    public AudioClip[] audioClips;



    public AllBossHealth AllBossHealth;
    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        player = FindAnyObjectByType<Player>().transform;
        AllBossHealth = GetComponent<AllBossHealth>();
    }
    void Update()
    {
        if (AllBossHealth.GetDeadStatus()){ anim.Play("dead"); return; }
        float distance = Vector2.Distance(transform.position, player.position);

        //--- Nếu đang dash thì chỉ chạy dash ---
        if (isDashing)
        {
            DashLogic();
            return;
        }

        //--- Trong tầm attack ---
        if (distance <= attackRange)
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            state = State.Attack;
            anim.Play("attack");
            return;
        }

        //--- Ngoài tầm attack → Run ---
        state = State.Run;
        anim.Play("run");

        // Hướng về player
        Vector2 dir = (player.position - transform.position).normalized;
        rb.linearVelocity = new Vector2(dir.x * moveSpeed, rb.linearVelocity.y);

        if ((dir.x > 0 && transform.localScale.x  < 0) || (dir.x < 0 && transform.localScale.x > 0))
        {
            Vector3 lo = transform.localScale;
            lo.x *= -1;
            transform.localScale = lo;
        }

        //--- Dash nếu cooldown xong và đang chạy ---
        if (Time.time >= lastDashTime + dashCooldown)
        {
            StartDash(dir);
        }
    }

    void StartDash(Vector2 dir)
    {
        isDashing = true;
        dashTimer = dashTime;
        lastDashTime = Time.time;

        state = State.Dash;
        anim.Play("dash");

        rb.linearVelocity = new Vector2(dir.x * dashSpeed, 0);
    }

    void DashLogic()
    {
        dashTimer -= Time.deltaTime;

        if (dashTimer <= 0)
        {
            isDashing = false;
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            state = State.Idle;
        }
    }

    public void PlayAttackSound()
    {
        FindAnyObjectByType<Audio_Management>().Play_VFX_Sound(audioClips[0], 1f);
    }
    public void PlayFootStepSound()
    {
        FindAnyObjectByType<Audio_Management>().Play_VFX_Sound(audioClips[1], 1f);
    }
}
