using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class BirdTouchPlayer : MonoBehaviour
{
    private void Start()
    {
        Destroy(gameObject, 8f);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.GetComponent<PlayerHealth>().PlayerTakeDamage(100f);
        }
        if (collision.gameObject.CompareTag("SwordBox") || collision.gameObject.CompareTag("fireball"))
        {
            Destroy(gameObject);
        }
    }
}
