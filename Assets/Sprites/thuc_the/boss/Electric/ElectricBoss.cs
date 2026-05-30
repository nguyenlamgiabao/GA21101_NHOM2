using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ElectricBoss : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public GameObject lightningPrefab;   // chiêu sét phóng đi 
    public GameObject lightningOfGod;    // chiêu lôi phạt
    public GameObject warningPrefab;     // cảnh báo trước chiêu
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
    public float skillACooldown = 6f;     // sét tại boss
    public float skillBCooldown = 8f;     // sét tại player
    public float skillWarningTime = 2f;   // thời gian cảnh báo

    private float meleeTimer = 0f;
    public float skillATimer = 0f;
    public float skillBTimer = 0f;
    private float warningTimer = 0f;

    private bool isUsingSkill = false;
    private GameObject currentWarning;
    private int nextSkill = 0; // 0 = A, 1 = B (xoay vòng)

    public AudioClip SpaceSound;
    public AudioClip AttackSound;
    public AudioClip ElectricEnergySound;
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
        
        if (player == null || GetComponent<ElectricBossBar>().GetDeadStatus()) return;
        animator.SetBool("isRun", rb.linearVelocity != Vector2.zero);
        float dist = Vector2.Distance(transform.position, player.position);
        FlipTowards(player.position.x);

        // update timers
        meleeTimer -= Time.deltaTime;
        skillATimer -= Time.deltaTime;
        skillBTimer -= Time.deltaTime;
        warningTimer -= Time.deltaTime;

        if (isUsingSkill)
        {
            rb.linearVelocity = Vector2.zero; // đứng im khi dùng chiêu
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

            // Boss chỉ chuẩn bị skill khi không dùng skill
            if (!isUsingSkill)
            {
                // ƯU TIÊN SKILL B
                if (skillBTimer <= 0f)
                {
                    PrepareSkill(1); // skill B
                    return;
                }

                // nếu B chưa xài được → xét skill A
                if (skillATimer <= 0f)
                {
                    PrepareSkill(0); // skill A
                    return;
                }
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
        Vector2 dir = (player.position - transform.position);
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
        Invoke(nameof(EndMelee), 0.3f); // khựng 0.3s rồi lại di chuyển
    }

    void EndMelee()
    {
        canMove = true;
    }

    void PrepareSkill(int skillIndex)
    {
        StartWarning();
        isUsingSkill = true;
        warningTimer = skillWarningTime;
        nextSkill = skillIndex; // lưu chiêu chuẩn bị dùng
    }

    void StartWarning()
    {
        rb.linearVelocity = Vector2.zero;
        canMove = false;
        if (currentWarning) Destroy(currentWarning);

        currentWarning = Instantiate(warningPrefab, transform);
        currentWarning.transform.localPosition = new Vector3(0f, 0.5f, 0f);
        currentWarning.transform.localScale /= 3;
    }

    void HandleSkillCast()
    {
        if (warningTimer > 0f) return;

        // thực hiện chiêu sau cảnh báo
        if (nextSkill == 0)
        {
            Instantiate(lightningPrefab, firePoint.position, Quaternion.identity);
            skillATimer = skillACooldown;
        }
        else if (nextSkill == 1)
        {
            Instantiate(lightningOfGod, player.position + new Vector3(0, 1.5f, 0), Quaternion.identity);
            skillBTimer = skillBCooldown;
        }

        if (currentWarning) Destroy(currentWarning);
        canMove = true;
        isUsingSkill = false;

        // đổi chiêu cho lần sau (luân phiên)
        nextSkill = (nextSkill == 0) ? 1 : 0;
    }

    void FlipTowards(float targetX)
    {
        bool faceRight = targetX > transform.position.x;
        Vector3 s = transform.localScale;
        s.x = Mathf.Abs(s.x) * (faceRight ? 1 : -1);
        transform.localScale = s;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, meleeRange);
    }
    public void PlaySpaceSound()
    {
        FindObjectOfType<Audio_Management>().Play_VFX_Sound(SpaceSound, 1f);
    }
    public void PlayAttackSound()
    {
        FindObjectOfType<Audio_Management>().Play_VFX_Sound(AttackSound, 1f);
    }
    public void PlayElectricEnergySound()
    {
        FindObjectOfType<Audio_Management>().Play_VFX_Sound(ElectricEnergySound, 1f);
    }

}
