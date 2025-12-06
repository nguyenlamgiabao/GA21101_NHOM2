using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class restHP : MonoBehaviour
{

    public float hpPerHit = 30f;

    public bool isPlayerIn = false;
    PlayerHealth health;
    PlayerHPBar PlayerHPBar;

    public float TimeHealing1Time = 1f;
    public float currentHealingTime = 0f;
    private void Start()
    {
        health = FindAnyObjectByType<PlayerHealth>();
        PlayerHPBar = FindAnyObjectByType<PlayerHPBar>();
    }
    private void Update()
    {
        if (currentHealingTime > 0f)
        {
            currentHealingTime -= Time.deltaTime;
        }
        if (isPlayerIn && health.Health < health.maxHealth && currentHealingTime <= 0f)
        {
            currentHealingTime = TimeHealing1Time;
            float healthToHeal = (health.maxHealth - health.Health > hpPerHit) ? hpPerHit : health.maxHealth - health.Health;
            health.Health += healthToHeal;
            PlayerHPBar.SetAmountFill(health.Health, health.maxHealth);
        }
        if (Input.GetKeyDown(KeyCode.P))
        {
            health.Health = health.maxHealth;
            PlayerHPBar.SetAmountFill(health.Health, health.maxHealth);
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            isPlayerIn = true;
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            isPlayerIn = false;
        }
    }
}
