using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CotLua : MonoBehaviour
{
    public float CotLua_Damage;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.GetComponent<PlayerHealth>().PlayerTakeDamage(CotLua_Damage);
        }
    }
}
