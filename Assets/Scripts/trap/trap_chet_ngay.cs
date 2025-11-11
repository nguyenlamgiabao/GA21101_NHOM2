using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class trap_chet_ngay : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.gameObject.GetComponent<PlayerHealth>().Player_Death();
        }
    }
}
