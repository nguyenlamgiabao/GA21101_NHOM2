using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Explosion_map : MonoBehaviour
{
    public float ExplosionDamage;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.GetComponent<PlayerHealth>().PlayerTakeDamage(ExplosionDamage);
        }
    }
    public void DestroyObject()
    {
        Destroy(gameObject);
    }
}
