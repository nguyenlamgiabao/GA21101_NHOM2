using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ElenorController : MonoBehaviour
{
    public enum State { RunToBoss, Attack, Wait, Dash }
    private State state;

    [Header("Refs")]
    public Transform boss;
    public Rigidbody2D rb;
    public Animator anim;

    [Header("Stats")]
    public float runSpeed = 3f;
    public float stopDistance = 1.2f;

    [Header("Attack")]
    public float attackInterval = 0.6f;
    public int maxCombo = 3;
    private float attackTimer;
    private int comboLeft;

    [Header("Wait")]
    public float waitTime = 1.2f;
    private float waitTimer;

    [Header("Dash")]
    public float dashCooldown = 4f;
    public float dashForce = 20f;
    private float dashTimer;

    void Start()
    {
        state = State.RunToBoss;
        dashTimer = dashCooldown;
    }

    void Update()
    {
        float dt = Time.deltaTime;

        // cooldown dash
        if (dashTimer > 0)
            dashTimer -= dt;

        switch (state)
        {
            case State.RunToBoss: Update_Run(dt); break;
            case State.Attack: Update_Attack(dt); break;
            case State.Wait: Update_Wait(dt); break;
            case State.Dash: Update_Dash(dt); break;
        }

        FlipToBoss();
    }

    // -------------------------------------------------------------
    // RUN
    // -------------------------------------------------------------
    void Update_Run(float dt)
    {
        float dist = Mathf.Abs(boss.position.x - transform.position.x);

        if (dashTimer <= 0)
        {
            EnterDash();
            return;
        }

        if (dist > stopDistance)
        {
            float dir = Mathf.Sign(boss.position.x - transform.position.x);
            rb.linearVelocity = new Vector2(runSpeed * dir, rb.linearVelocity.y);

            if (!IsCurrentAnim("run"))
                anim.Play("run");
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
            EnterAttack();
        }
    }

    // -------------------------------------------------------------
    // ATTACK
    // -------------------------------------------------------------
    void EnterAttack()
    {
        state = State.Attack;
        comboLeft = Random.Range(1, maxCombo + 1);
        attackTimer = 0f;
    }

    void Update_Attack(float dt)
    {
        attackTimer -= dt;

        if (attackTimer <= 0)
        {
            anim.Play("attack");   // animation event: AttackHit()

            comboLeft--;
            attackTimer = attackInterval;
        }

        if (comboLeft <= 0)
        {
            EnterWait();
        }
    }

    // -------------------------------------------------------------
    // WAIT
    // -------------------------------------------------------------
    void EnterWait()
    {
        state = State.Wait;
        waitTimer = waitTime;

        if (!IsCurrentAnim("idle"))
            anim.Play("idle");

        rb.linearVelocity = Vector2.zero;
    }

    void Update_Wait(float dt)
    {
        waitTimer -= dt;
        if (waitTimer <= 0)
        {
            state = State.RunToBoss;
        }
    }

    // -------------------------------------------------------------
    // DASH
    // -------------------------------------------------------------
    void EnterDash()
    {
        state = State.Dash;
        anim.Play("dash");

        dashTimer = dashCooldown;

        float dir = Mathf.Sign(boss.position.x - transform.position.x);
        rb.linearVelocity = Vector2.zero;
        rb.AddForce(Vector2.right * dir * dashForce, ForceMode2D.Impulse);
    }

    void Update_Dash(float dt)
    {
        // khi Dash animation kết thúc -> Attack 1 hit rồi Wait
        if (IsAnimFinished("dash"))
        {
            anim.Play("attack");
            EnterWait();
        }
    }

    // -------------------------------------------------------------
    // UTILS
    // -------------------------------------------------------------
    bool IsCurrentAnim(string name)
    {
        return anim.GetCurrentAnimatorStateInfo(0).IsName(name);
    }

    bool IsAnimFinished(string name)
    {
        return anim.GetCurrentAnimatorStateInfo(0).IsName(name) &&
               anim.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1f;
    }

    void FlipToBoss()
    {
        float dir = boss.position.x - transform.position.x;

        if (dir > 0 && transform.localScale.x < 0)
            transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), 1, 1);

        else if (dir < 0 && transform.localScale.x > 0)
            transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), 1, 1);
    }

    // -------------------------------------------------------------
    // BOSS CUTSCENE KILL
    // -------------------------------------------------------------
    public void TakeFatalHit()
    {
        rb.linearVelocity = Vector2.zero;
        anim.Play("dead");
        enabled = false;    // khóa AI
    }
}
