using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class frostGuadian : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public GameObject frostAttack;   // skill 1
    public GameObject iceAttack;    // skill 2 
    public GameObject iceCocoon;    // skill 3
    public GameObject warningPrefab;     // cảnh báo
    public Transform firePoint;

    private Rigidbody2D rb;
    private Animator animator;

    [Header("Movement")]
    public float moveSpeed = 3f;
    public float returnSpeed = 4f;
    public float detectionRange = 8f;
    public float meleeRange = 1.2f;
    public float stopDistance = 0.2f;
    private Vector2 homePos;
    private bool canMove = true;

    [Header("Combat")]
    public float meleeCooldown = 1.5f;
    public float skillCooldown = 6f;     // cooldown chiêu tại chỗ
    public float warningTime = 2f;

    private float meleeTimer = 0f;
    private float skillTimer = 0f;
    private float warningTimer = 0f;

    private bool isUsingSkill = false;
    private GameObject currentWarning;

    public AudioClip PunchSound;
    public AudioClip FootStep;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        homePos = transform.position;

        if (player == null)
        {
            var p = GameObject.FindGameObjectWithTag("Player");
            if (p) player = p.transform;
        }
    }

    void Update()
    {
        if (player == null) return;

        animator.SetBool("isRun", rb.linearVelocity != Vector2.zero);

        float dist = Vector2.Distance(transform.position, player.position);
        FlipTowards(player.position.x);

        meleeTimer -= Time.deltaTime;
        skillTimer -= Time.deltaTime;
        warningTimer -= Time.deltaTime;

        if (isUsingSkill)
        {
            rb.linearVelocity = Vector2.zero;
            HandleSkillCast();
            return;
        }

        if (dist <= detectionRange)
        {
            if (dist <= meleeRange && meleeTimer <= 0f)
            {
                DoMelee();
            }
            else
            {
                ChasePlayer();
            }

            // dùng skill khi hết cooldown
            if (skillTimer <= 0f && !isUsingSkill)
            {
                PrepareSkill();
            }
        }
        else
        {
            ReturnHome();
        }
    }

    void ChasePlayer()
    {
        if (!canMove) return;

        Vector2 dir = player.position - transform.position;
        dir.y = 0;

        Vector2 move = dir.normalized * moveSpeed;
        if (Mathf.Abs(dir.x) <= stopDistance) move.x = 0;

        rb.linearVelocity = new Vector2(move.x, rb.linearVelocity.y);
    }

    void ReturnHome()
    {
        if (!canMove) return;

        Vector2 dir = homePos - (Vector2)transform.position;
        dir.y = 0;

        if (dir.magnitude < 0.05f)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        Vector2 move = dir.normalized * returnSpeed;
        rb.linearVelocity = new Vector2(move.x, rb.linearVelocity.y);
    }

    void DoMelee()
    {
        canMove = false;
        rb.linearVelocity = Vector2.zero;
        animator.SetTrigger("attack");

        meleeTimer = meleeCooldown;
        Invoke(nameof(EndMelee), 0.3f);
    }

    void EndMelee()
    {
        canMove = true;
    }

    void PrepareSkill()
    {
        StartWarning();
        isUsingSkill = true;
        warningTimer = warningTime;
    }

    void StartWarning()
    {
        rb.linearVelocity = Vector2.zero;
        canMove = false;

        if (currentWarning) Destroy(currentWarning);

        currentWarning = Instantiate(warningPrefab, transform);
        currentWarning.transform.localPosition = new Vector3(0f, 0.5f, 0f);
    }

    void HandleSkillCast()
    {
        if (warningTimer > 0f) return;

        // RANDOM SKILL
        int randomSkill = Random.Range(0, 3); // 0 hoặc 1

        GameObject prefabToUse = (randomSkill == 0)
            ? frostAttack    // Skill 1
            : (randomSkill == 1) 
            ? iceAttack : //skill 2
            iceCocoon; // Skill 3


        // TUNG SKILL
        
        GameObject frostSkill = Instantiate(prefabToUse, firePoint.position, Quaternion.identity);
        if (randomSkill == 1 || randomSkill == 2)
        {
            frostSkill.transform.position = player.position + new Vector3(0f, -0.5f, 0f);
        }
        Vector3 frostLo = frostSkill.transform.localScale;
        frostLo.x = transform.localScale.x > 0 ? Mathf.Abs(frostLo.x) * -1 : Mathf.Abs(frostLo.x) * 1;
        frostSkill.transform.localScale = frostLo;

        // RESET
        skillTimer = skillCooldown;

        if (currentWarning) Destroy(currentWarning);

        canMove = true;
        isUsingSkill = false;
    }

    void FlipTowards(float targetX)
    {
        bool faceRight = targetX > transform.position.x;
        Vector3 s = transform.localScale;
        s.x = Mathf.Abs(s.x) * (faceRight ? -1 : 1);
        transform.localScale = s;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, meleeRange);
    }
    public void PlayPunchSound()
    {
        FindObjectOfType<Audio_Management>().Play_VFX_Sound(PunchSound, 1f);
    }
    public void PlayFootStepSound()
    {
        FindObjectOfType<Audio_Management>().Play_VFX_Sound(FootStep, 1f);
    }
}
