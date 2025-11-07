using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float Speed = 5f;

    [Header("Position Settings")]
    public float PosStart;
    public float PosEnd;
    private bool movingRight = true;

    [Header("Component Settings")]
    private Animator animator;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        Move();
    }


    void Move()
    {
        animator.SetBool("IsWalk", true);
        if (movingRight)
        {
            transform.Translate(Vector2.right * Speed * Time.deltaTime);
            if (transform.position.x >= PosEnd)
            {
                movingRight = false;
                Flip();
            }
        }
        else
        {
            transform.Translate(Vector2.left * Speed * Time.deltaTime);
            if (transform.position.x <= PosStart)
            {
                movingRight = true;
                Flip();
            }
        }
    }
    void Flip()
    {
        Vector3 localScale = transform.localScale;
        localScale.x *= -1;
        transform.localScale = localScale;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawLine(new Vector2(PosStart, transform.position.y - 0.5f), new Vector2(PosStart, transform.position.y + 0.5f));
        Gizmos.DrawLine(new Vector2(PosEnd, transform.position.y - 0.5f), new Vector2(PosEnd, transform.position.y + 0.5f));
    }

}
