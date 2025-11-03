using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    public float Player_Speed = 5f;

    [Header("Player Jump")]
    private bool isGrounded;
    public float Player_Jump_Force = 6f;

    [Header("Khai Bao")]
    private Rigidbody2D rb;
    private Animator animator;
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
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
        rb.velocity = new Vector2(InputX * Player_Speed, rb.velocity.y);
    }
    //Dieu khien player nhay
    void PlayerJump()
    {
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.AddForce(Player_Jump_Force * Vector2.up, ForceMode2D.Impulse);
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }
    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
        }
    }
}
