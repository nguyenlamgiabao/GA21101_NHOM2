using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RUSHObj_Flame : MonoBehaviour
{
    public float speed = 2f; // tốc độ di chuyển

    void Update()
    {
        // Di chuyển thẳng sang phải
        transform.position += Vector3.right * speed * Time.deltaTime;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.GetComponent<PlayerHealth>().PlayerTakeDamage(99999999f);
        }
    }
}
