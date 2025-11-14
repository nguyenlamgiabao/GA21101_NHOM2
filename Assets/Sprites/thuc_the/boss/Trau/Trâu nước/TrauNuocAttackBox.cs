using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrauNuocAttackBox : MonoBehaviour
{
    public float NormalDamage;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            NormalDamage = GetComponentInParent<TrauNuocAttackSystem>().GetNormalDamage();
            collision.GetComponent<PlayerHealth>().PlayerTakeDamage(NormalDamage);
        }
    }
}
