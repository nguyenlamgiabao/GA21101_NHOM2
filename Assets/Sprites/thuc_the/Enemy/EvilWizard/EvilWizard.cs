
using Unity.VisualScripting;
using UnityEngine;

public class EvilWizard : MonoBehaviour
{
    [Header("References")]
    private Transform playerTransform;

    [Header("Settings")]
    public float DistanceToGoHome = 15f;      // ƯU TIÊN 1: Xa hơn → VỀ NHÀ NGAY
    public float DistanceToMove = 10f;        // Đuổi theo nếu < 10
    public float DistanceToMeleAttack = 1f;   // Đánh nếu < 1
    public float Speed = 4f;

    private Vector3 homePosition;
    private Rigidbody2D rb;
    private Animator animator;
    private bool isReturningHome = false;

    private void Start()
    {
        var player = GameObject.FindObjectOfType<Player>();
        if (player != null)
            playerTransform = player.transform;

        homePosition = transform.position;
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    private void Update()
    {
        if (playerTransform == null) return;

        float distToPlayer = Vector2.Distance(transform.position, playerTransform.position);
        float distToHome = Vector2.Distance(transform.position, homePosition);

        // ƯU TIÊN CAO NHẤT: Player xa → VỀ NHÀ NGAY LẬP TỨC
        if (distToPlayer > DistanceToGoHome)
        {
            ReturnHome(distToHome);
            return; // NGỪNG HẾT, KHÔNG LÀM GÌ KHÁC
        }

        // Đã gần nhà và đang về → DỪNG LẠI
        if (isReturningHome && distToHome < 0.5f)
        {
            ArriveHome();
            return;
        }

        // Đang về nhà → TIẾP TỤC VỀ (không cho player chen ngang)
        if (isReturningHome)
        {
            ReturnHome(distToHome);
            return;
        }

        // XEM XỬ LÝ PLAYER (khi player đã < 15)
        if (distToPlayer <= DistanceToMeleAttack)
        {
            MeleAttack();
        }
        else if (distToPlayer <= DistanceToMove)
        {
            MoveToPlayer();
        }
        else
        {
            StopMoving();
        }
    }

    void MoveToPlayer()
    {
        Vector2 direction = (playerTransform.position - transform.position).normalized;
        rb.velocity = new Vector2(direction.x * Speed, rb.velocity.y);
        FlipSprite(direction.x);
    }

    void MeleAttack()
    {
        rb.velocity = Vector2.zero;
        int randomAttack = Random.Range(1, 3);
        animator.SetTrigger("Attack" + randomAttack);
    }

    void ReturnHome(float distToHome)
    {
        isReturningHome = true;
        Vector2 direction = (homePosition - transform.position).normalized;
        rb.velocity = new Vector2(direction.x * Speed, rb.velocity.y);
        FlipSprite(direction.x);
    }

    void ArriveHome()
    {
        isReturningHome = false;
        rb.velocity = Vector2.zero;
        transform.position = homePosition; // Snap về đúng vị trí
    }

    void StopMoving()
    {
        rb.velocity = Vector2.zero;
    }

    void FlipSprite(float directionX)
    {
        if (directionX != 0)
            transform.localScale = new Vector3(Mathf.Sign(directionX), 1, 1);
    }

    // Debug Gizmos
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, DistanceToMeleAttack);

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, DistanceToMove);

        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, DistanceToGoHome);

        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(homePosition, 0.5f);
    }
}
