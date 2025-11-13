using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class ElectricBossBar : MonoBehaviour
{
    public float Health;
    public float MaxHealth;
    public float fillAmount;
    private float DamageTaken;
    public Image HealthBarImage;
    private void Start()
    {
        Health = MaxHealth;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("SwordBox"))
        {
            DamageTaken = FindObjectOfType<PlayerAttack>().GetDamage();
            TakeDamage();
        }
        if (collision.gameObject.CompareTag("fireball"))
        {
            DamageTaken = FindObjectOfType<fireBall>().GetDamage();
            TakeDamage();
        }
    }
    void TakeDamage()
    {
        Health -= DamageTaken;
        ChangeFillAmount();
    }
    void ChangeFillAmount()
    {
        HealthBarImage.fillAmount = Health / MaxHealth; 
    }
}
