using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boss_Scene_5 : MonoBehaviour
{
    public float Point_B;
    public float Boss_Speed;
    private Rigidbody2D rb;
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void Boss_Movement_from_start_to_B()
    {
        if (transform.position.x <= Point_B)
        {
            rb.velocity = new Vector2(Boss_Speed * Vector2.right.x, rb.velocity.y);
        }
        else
        {
            rb.velocity = Vector2.zero;
        }
    }
}
