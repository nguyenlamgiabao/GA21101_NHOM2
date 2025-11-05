using System.Collections;
using System.Collections.Generic;
using System.Net;
using UnityEngine;

public class Player : MonoBehaviour
{
    float pull_push_speed;
    private bool isSpeedDownWhenPullOrPush;
    private float InputX;

    [Header("Pull and Push")]
    private bool isPull_Push;
    private Rigidbody2D Object_Pull_Push_RB2D;


    [Header("Player Movement")]
    public float Player_Speed = 5f;
    public AudioClip Player_FootStep_Sound;
    private bool isRight;

    [Header("Dust control")]
    public GameObject dustPrefab_Run;
    public Transform dustPoint;
    public GameObject dustPrefab_Jump;

    [Header("Player Jump")]
    private bool isGrounded;
    public float Player_Jump_Force = 6f;
    public AudioClip Player_Landing_Sound;
    public AudioClip Player_Jumping_Sound;
    
    [Header("Khai Bao")]
    private Rigidbody2D rb;
    private Animator animator;
    private AudioSource audioSource;

    [Header("Player_Dead")]
    public GameObject GameOverUI;
    public AudioClip DeadSound;

    [Header("Attack")]
    public int Damage;
    public float Attack_cd = 1f;
    public float current_Attack_cd;
    public AudioClip OnePunchhhhh_sound;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
        pull_push_speed = Player_Speed;
    }

    // Update is called once per frame
    void Update()
    {
        PlayerMovement();
        PlayerJump();
        PlayerAttack(); 
        //PlayerPull_Push();
    }
    //void PlayerPull_Push()
    //{
        
        
    //    animator.SetBool("isPush", InputX != 0 && Input.GetMouseButton(0));
    //    animator.SetBool("isPushingStay", InputX == 0 && Input.GetMouseButton(0));
    //    if (!Input.GetMouseButton(0))
    //    {
    //        animator.SetBool("isPush", false);
    //        animator.SetBool("isPushingStay", false);
    //        Player_Speed = pull_push_speed;
    //        isSpeedDownWhenPullOrPush = false;
    //    }
    //    if (isPull_Push)
    //    {
    //        if (!isSpeedDownWhenPullOrPush)
    //        {
    //            Player_Speed *= 0.5f;
    //            isSpeedDownWhenPullOrPush = true;
    //        }
    //        Object_Pull_Push_RB2D.velocity = new Vector2(InputX * Player_Speed, Object_Pull_Push_RB2D.velocity.y);
    //    }
    //}
    //private void OnTriggerEnter2D(Collider2D collision)
    //{
    //    if (collision.gameObject.CompareTag("Pushable"))
    //    {
    //        Object_Pull_Push_RB2D = collision.attachedRigidbody;
    //        isPull_Push = true;
    //    }
    //}
    //private void OnTriggerExit2D(Collider2D collision)
    //{
    //    if (collision.gameObject.CompareTag("Pushable"))
    //    {
    //        Object_Pull_Push_RB2D = null;
    //        isPull_Push = false;
    //    }
    //}
    void PlayerMovement()
    {
        
        InputX = Input.GetAxisRaw("Horizontal");

        rb.velocity = new Vector2(InputX * Player_Speed, rb.velocity.y);

        //if (!isPull_Push && !Input.GetMouseButton(0))
        //{
            if (InputX > 0 && isRight && !isPull_Push) { FLipX(); isRight = false; }
            else if (InputX < 0 && !isRight && !isPull_Push) { FLipX(); isRight = true; }
        //}

        //animator.SetBool("isRun", InputX != 0 && isGrounded && !isPull_Push && !Input.GetMouseButton(0));
        animator.SetBool("isRun", InputX != 0 && isGrounded);
    }

    void FLipX()
    {
        Vector3 lo = transform.localScale;
        lo.x *= -1;
        transform.localScale = lo;
    }

    void PlayerAttack()
    {
        if (current_Attack_cd > 0)
        {
            current_Attack_cd -= Time.deltaTime;
            return;
        }
        if (Input.GetMouseButton(0) && current_Attack_cd <= 0 && Input.GetKey(KeyCode.LeftShift))
        {
            animator.SetTrigger("attack");
            current_Attack_cd = Attack_cd;
            PlayOnePunchhhhhhh();
        }
    }
    //Dieu khien player di chuyen trai phai
    
    public void SpawnDust()
    {
        GameObject dust = Instantiate(dustPrefab_Run, dustPoint.position, Quaternion.identity);
        Destroy(dust, 0.6f);
    }
    public void SpawnLandingDust()
    {
        GameObject dust = Instantiate(dustPrefab_Jump, dustPoint.position, Quaternion.identity);
        Destroy(dust, 0.9f);
    }
    
    //Dieu khien player nhay
    void PlayerJump()
    {
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.AddForce(Player_Jump_Force * Vector2.up, ForceMode2D.Impulse);
            Play_Jump_Sound();
            
        }
    }
    //set dieu kien Ground
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
            animator.SetBool("isJump", false);
            SpawnLandingDust();
            Play_Landing_Sound();
        }
    }
    public void Play_Landing_Sound()
    {
        FindObjectOfType<Audio_Management>().Play_VFX_Sound(Player_Landing_Sound, 1f);
    }
    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
            animator.SetBool("isJump", true);
            SpawnLandingDust();
        }
    }
    //nguoi choi chet
    public void Player_Death()
    {
        GameOverUI.SetActive(true);
        FindObjectOfType<Audio_Management>().Play_VFX_Sound(DeadSound, 1);
        gameObject.SetActive(false);
    }
    //am thanh danh cua player
    public void PlayOnePunchhhhhhh()
    {
        FindObjectOfType<Audio_Management>().Play_VFX_Sound(OnePunchhhhh_sound, 1);
    }

    //am thanh jump
    public void Play_Jump_Sound()
    {
        FindObjectOfType<Audio_Management>().Play_VFX_Sound(Player_Jumping_Sound, 1);
    }

    //am thanh tieng buoc chan
    public void Play_PlayerFootStep_Sound()
    {
        FindObjectOfType<Audio_Management>().Play_VFX_Sound(Player_FootStep_Sound, 1f);
    }    
}
