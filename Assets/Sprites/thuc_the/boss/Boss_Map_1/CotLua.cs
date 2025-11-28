using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CotLua : MonoBehaviour
{
    public float lifeTime = 2f;
    public float CotLua_Damage;
    private void Start()
    {
        Destroy(gameObject, lifeTime);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.GetComponent<PlayerHealth>().PlayerTakeDamage(CotLua_Damage);
        }
    }
}
