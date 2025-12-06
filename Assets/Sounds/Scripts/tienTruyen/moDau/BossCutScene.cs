using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BossCutScene : MonoBehaviour
{
    [Header("Cutscene Manager")]
    public MoDau cutsceneManager;
    public enum Mode { Physics, Transform }      // Physics = dùng Rigidbody2D, Transform = fallback
    public Mode moveMode = Mode.Physics;

    [Header("Refs")]
    public Transform player;                     // kéo Player vào đây
    public Animator anim;                        // Animator (không dùng Root Motion)
    public Rigidbody2D rb;                       // Nếu mode = Physics cần có

    [Header("Stats")]
    public float maxHP = 300;
    [HideInInspector] public float currentHP;
    public float attack = 20;
    public float defense = 5;

    [Header("AI")]
    public bool startAIOnStart = false;          // bật hay tắt AI khi Start
    public bool canAI = false;                   // internal control
    public float moveSpeed = 3f;                 // horizontal speed
    public float attackRange = 1.5f;
    public float attackCooldown = 1f;
    public Image bossHealthBar;

    [Header("Dash to Elenor (cutscene)")]
    public float dashDuration = 0.12f;

    // internal
    float lastAttackTime;
    bool isDead = false;
    Vector3 lastPosition;
    StateName prevAnim = StateName.None;

    enum StateName { None, Idle, Run, Attack, Dead }

    void Start()
    {
        currentHP = maxHP;
        lastAttackTime = -999f;
        if (startAIOnStart) EnableAI(true);
        PlayAnimOnce("idle");
    }

    void FixedUpdate()
    {
        if (!canAI || isDead) return;

        if (moveMode == Mode.Physics)
            PhysicsMove();
        else
            TransformMove();
    }

    // ---------------- Physics movement (preferred) ----------------
    void PhysicsMove()
    {
        if (player == null) return;
        float dist = Vector2.Distance(transform.position, player.position);

        if (dist > attackRange)
        {
            // move
            Vector2 dir = (player.position - transform.position).normalized;
            float targetVX = dir.x * moveSpeed;
            rb.velocity = new Vector2(targetVX, rb.velocity.y);
            Flip(dir.x);
            PlayAnimOnce("run");
        }
        else
        {
            // attack
            rb.velocity = new Vector2(0, rb.velocity.y);
            TryAttack();
        }
    }

    // ---------------- Transform fallback (if physics blocked) ----------------
    void TransformMove()
    {
        if (player == null) return;
        float dist = Vector2.Distance(transform.position, player.position);

        if (dist > attackRange)
        {
            Vector3 dir = (player.position - transform.position).normalized;
            transform.position += new Vector3(dir.x * moveSpeed * Time.fixedDeltaTime, 0f, 0f);
            Flip(dir.x);
            PlayAnimOnce("run");
        }
        else
        {
            PlayAnimOnce("idle");
            TryAttack();
        }
    }

    // ---------------- Attack control ----------------
    void TryAttack()
    {
        if (Time.time - lastAttackTime >= attackCooldown)
        {
            lastAttackTime = Time.time;
            PlayAnimOnce("attack");
            // Damage should be applied by animation event calling DealDamage()
        }
    }

    // ---------------- Public control ----------------
    public void EnableAI(bool enable)
    {
        canAI = enable;
        if (!enable)
        {
            if (moveMode == Mode.Physics && rb != null) rb.velocity = Vector2.zero;
            PlayAnimOnce("idle");
        }
        Debug.Log($"[Boss] AI {(enable ? "enabled" : "disabled")}");
    }

    public void TakeDamage(float dmg)
    {
        if (isDead) return;
        float real = Mathf.Max(dmg - defense, 1);
        currentHP -= real;
        Debug.Log($"[Boss] Took {real} dmg, hp {currentHP}/{maxHP}");
        PlayAnimOnce("hit");

        changeHealthBar();
        if (currentHP <= 0)
        {
            StartCoroutine(DeathSequence());
        }
    }

    IEnumerator DeathSequence()
    {
        isDead = true;
        EnableAI(false);
        PlayAnimOnce("dead");
        yield return new WaitForSeconds(1f);
        // gọi cutscene manager nếu có
        var cs = GetComponent<MonoBehaviour>(); // placeholder if you want
        Debug.Log("[Boss] Death sequence end");
        yield return cutsceneManager.BossDeathCutscene();

    }

    // ---------------- Dash to Elenor (cutscene) ----------------
    public void PlayStabElenor()
    {
        StartCoroutine(DashAndStab());
    }

    IEnumerator DashAndStab()
    {
        GameObject el = GameObject.FindWithTag("Elenor");
        if (el == null) { Debug.LogWarning("[Boss] Elenor not found"); yield break; }

        Transform target = el.transform;

        // If using physics, temporarily disable simulation so animator/physics don't fight
        bool usingPhysics = (moveMode == Mode.Physics && rb != null);
        if (usingPhysics)
        {
            rb.simulated = false;
        }

        float t = 0f;
        Vector3 start = transform.position;
        Flip(Mathf.Sign(target.position.x - transform.position.x));
        while (t < dashDuration)
        {
            t += Time.deltaTime;
            transform.position = Vector3.Lerp(start, target.position, t / dashDuration);
            yield return null;
        }

        // ensure exactly on target
        transform.position = target.position;
        PlayAnimOnce("attack");   // dùng anim.Play bằng tên clip "attack"
        yield return null;

        // re-enable physics after small delay
        if (usingPhysics)
        {
            yield return new WaitForSeconds(0.1f);
            rb.simulated = true;
        }
        StartCoroutine(DashDanStabPlayer());
        player.GetComponent<Animator>().SetBool("isCrouch", true);
    }
    IEnumerator DashDanStabPlayer()
    {
        GameObject el = GameObject.FindWithTag("Player");
        if (el == null) { Debug.LogWarning("[Boss] Player not found"); yield break; }

        Transform target = el.transform;

        // If using physics, temporarily disable simulation so animator/physics don't fight
        bool usingPhysics = (moveMode == Mode.Physics && rb != null);
        if (usingPhysics)
        {
            rb.simulated = false;
        }

        float t = 0f;
        Vector3 start = transform.position;
        Flip(Mathf.Sign(target.position.x - transform.position.x));
        while (t < dashDuration)
        {
            t += Time.deltaTime;
            transform.position = Vector3.Lerp(start, target.position, t / dashDuration);
            yield return null;
        }

        // ensure exactly on target
        transform.position = target.position;
        PlayAnimOnce("attack");   // dùng anim.Play bằng tên clip "attack"
        yield return null;

        // re-enable physics after small delay
        if (usingPhysics)
        {
            yield return new WaitForSeconds(0.1f);
            rb.simulated = true;
        }
    }

    // ---------------- Animation-safe play helper ----------------
    void PlayAnimOnce(string animName)
    {
        // nếu đang ở tên đó thì thôi
        if (prevAnim.ToString().ToLower() == animName.ToLower()) return;

        // play animation
        if (anim != null)
        {
            anim.Play(animName);
            prevAnim = ParseAnimName(animName);
        }
    }

    StateName ParseAnimName(string n)
    {
        switch (n.ToLower())
        {
            case "run": return StateName.Run;
            case "idle": return StateName.Idle;
            case "attack": return StateName.Attack;
            case "dead": return StateName.Dead;
            default: return StateName.None;
        }
    }

    void Flip(float dirX)
    {
        if (dirX == 0) return;
        float sx = dirX > 0 ? Mathf.Abs(transform.localScale.x) : -Mathf.Abs(transform.localScale.x);
        transform.localScale = new Vector3(sx, transform.localScale.y, transform.localScale.z);
    }

    // ---------------- Animation events ----------------
    // Gọi từ animation event
    //public void DealDamage()
    //{
    //    if (player == null) return;
    //    var ph = player.GetComponent<PlayerHealth>();
    //    if (ph != null) ph.PlayerTakeDamage(attack);
    //    else Debug.Log("[Boss] PlayerHealth not found");
    //}

    // Gọi từ animation event khi stab animation đến frame hit
    public void StabHit()
    {
        GameObject el = GameObject.FindWithTag("Elenor");
        if (el) el.GetComponent<ElenorController>()?.TakeFatalHit();
    }

    public void PowerUp()
    {
        maxHP = 99999;
        currentHP = maxHP;attack = 100f;
    }
    // ---------------- Debug helpers ----------------
    void Update()
    {
        //// debug key: K để bật AI thủ công, L để tắt
        //if (Input.GetKeyDown(KeyCode.K)) EnableAI(true);
        //if (Input.GetKeyDown(KeyCode.L)) EnableAI(false);
    }
    void changeHealthBar()
    {
        bossHealthBar.fillAmount = currentHP / maxHP;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("SwordBox"))
        {
            TakeDamage(collision.GetComponentInParent<PlayerAttack>().GetDamage());
        }
        if (collision.gameObject.CompareTag("fireball"))
        {
            TakeDamage(collision.GetComponent<fireBall>().GetDamage());
        }
    }
}
