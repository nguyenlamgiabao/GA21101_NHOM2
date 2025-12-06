using System.Collections;
using UnityEngine;

public class EnemyThrowAttack : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject swordPrefab;        // Prefab vũ khí
    [SerializeField] private Transform throwPoint;          // Điểm ném
    [SerializeField] private Transform player;              // Player target
    private Animator animator;

    [Header("Attack Settings")]
    [SerializeField] private float throwForce = 10f;        // Lực ném
    [SerializeField] private float throwCooldown = 2f;      // Thời gian giữa mỗi lần ném
    [SerializeField] private float meleeRange = 2f;         // Khoảng cách cận chiến
    [SerializeField] private float throwRange = 8f;         // Khoảng cách ném

    private float cooldownTimer;
    private bool canAttack = true;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    private void Update()
    {
        if (player == null) return;

        // Kiểm tra hướng nhìn theo vị trí player
        FlipTowardsPlayer();

        float distance = Vector2.Distance(transform.position, player.position);

        // Cooldown đếm ngược
        if (!canAttack)
        {
            cooldownTimer -= Time.deltaTime;
            if (cooldownTimer <= 0)
                canAttack = true;
        }

        // Nếu player trong tầm gần => chém
        if (distance <= meleeRange && canAttack)
        {
            MeleeAttack();
        }
        // Nếu player trong tầm ném => ném
        else if (distance <= throwRange && canAttack)
        {
            RangedAttack();
        }
    }

    private void FlipTowardsPlayer()
    {
        if (player == null) return;

        Vector3 localScale = transform.localScale;
        if (player.position.x > transform.position.x)
            localScale.x = Mathf.Abs(localScale.x);
        else
            localScale.x = -Mathf.Abs(localScale.x);

        transform.localScale = localScale;
    }

    private void MeleeAttack()
    {
        animator.SetTrigger("Attack1"); // animation chém
        canAttack = false;
        cooldownTimer = throwCooldown;
    }

    private void RangedAttack()
    {
        animator.SetTrigger("Attack3"); // animation ném
        canAttack = false;
        cooldownTimer = throwCooldown;
    }

    // Hàm này được gọi bằng **Animation Event** trong Attack3 animation
    public void ThrowWeapon()
    {
        if (swordPrefab == null || throwPoint == null) return;

        GameObject sword = Instantiate(swordPrefab, throwPoint.position, Quaternion.identity);

        Rigidbody2D rb = sword.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            // Hướng bay theo hướng enemy đang nhìn
            float direction = transform.localScale.x > 0 ? 1f : -1f;
            rb.AddForce(new Vector2(direction * throwForce, 0), ForceMode2D.Impulse);
        }

        // Gắn script xoay cho kiếm
        sword.AddComponent<RotateWeapon>();
    }
}
