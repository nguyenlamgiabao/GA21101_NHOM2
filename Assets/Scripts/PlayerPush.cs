using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerPush : MonoBehaviour
{
    public float pushSpeed;
    public Transform handPoint;
    public float distanceToPush = 1f;

    private GameObject currentObject;
    private Rigidbody2D rb;
    private Animator animator;

    private bool isPushing;
    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();
        pushSpeed = GetComponent<Player>().GetPlayerSpeed();
    }

    // Update is called once per frame
    void Update()
    {
        pushing();
    }
    void pushing()
    {
        float InputX = Input.GetAxisRaw("Horizontal");


        bool isPressingE = Input.GetKey(KeyCode.E);
        bool isMoving = Mathf.Abs(InputX) > 0.1f; 

        if (isPressingE)
        {
            if (isMoving)
            {
                animator.SetBool("isPush", true);
                animator.SetBool("isPushingStay", false);
            }
            else
            {
                animator.SetBool("isPush", false);
                animator.SetBool("isPushingStay", true);
            }
        }
        else
        {
            StopPushing();
            animator.SetBool("isPush", false);
            animator.SetBool("isPushingStay", false);
        }


        if (Input.GetKey(KeyCode.E))
        {
            if (currentObject != null)
            {
                float distance = Vector2.Distance(handPoint.position, currentObject.transform.position);
                if (distance <= distanceToPush && !isPushing)
                {
                    isPushing = true;
                    rb.velocity = new Vector2(InputX * pushSpeed, rb.velocity.y);
                    
                    Debug.Log("dang keo vat");
                }
                else if (distance > distanceToPush && isPushing) 
                {
                    StopPushing();
                    Debug.Log("qua tam");
                }
            }
        }
        else
        {
            StopPushing();

        }
    }
    void StopPushing()
    {
        if (currentObject != null)
        {
            isPushing = false;
            rb.velocity = Vector2.zero;
            rb.bodyType = RigidbodyType2D.Static;
            currentObject = null;
            rb = null;
            //isPushing = false;
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Pushable"))
        {
            currentObject = collision.gameObject;
            rb = collision.GetComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Dynamic;
            Debug.Log("cham vao");
            isPushing = true;
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject == currentObject)
        {
            StopPushing();
            Debug.Log("khong cham");
        }
    }
    public bool IsPushing()
    {
        return isPushing;
    }
}
