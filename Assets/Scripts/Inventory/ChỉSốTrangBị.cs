using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChỉSốTrangBị : MonoBehaviour
{
    public float WeaponDamage;
    public float HealthAmount;
    public float ArmorAmount;
    public float HealthAmount;

    public bool isEquipped = false;

    public delegate void OnEquipChange(float weapon, float armor);
    public static event OnEquipChange EquipChanged;

    public void Equip()
    {
        if (isEquipped) return;   // CHẶN CỘNG TRÙNG

        isEquipped = true;
        StatPlayer player = FindObjectOfType<StatPlayer>();
        PlayerHealth playerHealth = FindObjectOfType<PlayerHealth>();
        if (playerHealth.maxHealth == playerHealth.Health)
        {
            playerHealth.Health += this.HealthAmount;
        }


        playerHealth.maxHealth += this.HealthAmount;
        player.HealthAmount += this.HealthAmount;
        player.WeaponDamage += this.WeaponDamage;
        player.ArmorAmount += this.ArmorAmount;
        player.HealthAmount += this.HealthAmount;
    }

    public void UnEquip()
    {
        if (!isEquipped) return;   // Nếu chưa được trang bị thì thôi

        isEquipped = false;        // RẤT QUAN TRỌNG
        StatPlayer player = FindObjectOfType<StatPlayer>();
        PlayerHealth playerHealth = FindObjectOfType<PlayerHealth>();
        if (playerHealth.maxHealth == playerHealth.Health)
        {
            playerHealth.Health -= this.HealthAmount;
        }


        playerHealth.maxHealth -= this.HealthAmount;
        player.HealthAmount -= this.HealthAmount;
        player.WeaponDamage -= this.WeaponDamage;
        player.ArmorAmount -= this.ArmorAmount;
        player.HealthAmount -= this.HealthAmount;
    }
}
