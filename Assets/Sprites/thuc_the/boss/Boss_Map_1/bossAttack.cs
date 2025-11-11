using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class bossAttack : MonoBehaviour
{
    private bossMapController bossController;

    public float bossDamage;
    void Start()
    {
        // Tìm script BossController trong object cha
        bossController = GetComponentInParent<bossMapController>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Nếu va vào box của player (thân người)
        if (collision.CompareTag("Player"))
        {
            // Gọi hàm TakeDamage() trong Player
            var player = collision.GetComponent<PlayerHealth>();
            if (player != null)
            {
                player.PlayerTakeDamage(bossDamage);
            }
        }

        // Nếu va vào sword box (kiếm của player)
        if (collision.CompareTag("SwordBox"))
        {
            if (bossController != null)
            {
                bossController.StunForSeconds(3f);
            }
        }
    }
}
