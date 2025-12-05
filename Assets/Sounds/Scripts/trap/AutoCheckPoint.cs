using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AutoCheckPoint : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PlayerCheckPoint pc = collision.GetComponent<PlayerCheckPoint>();
            pc.checkpoint = transform;
        }
    }
}
