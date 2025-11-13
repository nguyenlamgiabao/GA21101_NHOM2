using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ConTrauHealth : MonoBehaviour
{
    public float Health;
    public float MaxHealth;

    public float DamageTaken;

    public GameObject ObjectToSpawn;
    // Start is called before the first frame update
    void Start()
    {
        Health = MaxHealth;
        GetComponent<TrauHealthBar>().SetHealth(Health);
        GetComponent<TrauHealthBar>().SetMaxHealth(MaxHealth);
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
    void dead()
    {
        Destroy(gameObject);
        ObjectToSpawn.SetActive(true);
    }
    void TakeDamage()
    {
        Health -= DamageTaken;
        GetComponent<TrauHealthBar>().SetHealth(Health);
        GetComponent<TrauHealthBar>().SetAmmoutFill();
        if (Health <= 0f)
        {
            dead();
        }
    }
}
