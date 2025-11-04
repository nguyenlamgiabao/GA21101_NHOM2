using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    [Header("Player Movement")]
    public float Player_Speed = 5f;
    public AudioClip Player_FootStep_Sound;

    [Header("Player Jump")]
    private bool isGrounded;
    public float Player_Jump_Force = 6f;
    private bool isRight;

    [Header("Khai Bao")]
    private Rigidbody2D rb;
    private Animator animator;
    private AudioSource audioSource;

    [Header("Player_Dead")]
    public GameObject GameOverUI;
    public AudioClip DeadSound;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        PlayerMovement();
        PlayerJump();
    }
    //Dieu khien player di chuyen trai phai
    void PlayerMovement()
    {
        float InputX = Input.GetAxisRaw("Horizontal");
        animator.SetBool("isRun", InputX != 0 && isGrounded);
        rb.velocity = new Vector2(InputX * Player_Speed, rb.velocity.y);
        if (InputX > 0 && isRight)
        {
            isRight = false;
            FLipX();
        }
        else if (InputX < 0 && !isRight)
        {
            isRight = true;
            FLipX();
        }
    }
    void FLipX()
    {
        Vector3 lo = transform.localScale;
        lo.x *= -1;
        transform.localScale = lo;
    }
    //Dieu khien player nhay
    void PlayerJump()
    {
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.AddForce(Player_Jump_Force * Vector2.up, ForceMode2D.Impulse);
        }
    }
    //set dieu kien Ground
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
            animator.SetBool("isJump", false);
        }
    }
    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
            animator.SetBool("isJump", true);
        }
    }
    //nguoi choi chet
    public void Player_Death()
    {
        GameOverUI.SetActive(true);
        FindObjectOfType<Audio_Management>().Play_VFX_Sound(DeadSound);
        gameObject.SetActive(false);
    }
    public void Play_PlayerFootStep_Sound()
    {
        if (audioSource == null) Debug.LogError("audioSource NULL nè!");
        if (Player_FootStep_Sound == null) Debug.LogError("Chýa gán FootStep Sound!");
        audioSource.PlayOneShot(Player_FootStep_Sound);
    }
}
