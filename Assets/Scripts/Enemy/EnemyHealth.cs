using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public float Health;
    private Animator Animator;
    // Start is called before the first frame update
    void Start()
    {
        Animator = GetComponent<Animator>();   
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void dead()
    {
        Animator.SetTrigger("Dead");
        Destroy(gameObject, 0.5f);
    }
    void ChangeHealth()
    {
        //Animator.SetTrigger("takehit");
        if (Health < 0)
        {

            dead();
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("SwordBox"))
        {
            float damageTaken = FindAnyObjectByType<Player>().GetDamage();
            Health -= damageTaken;
            ChangeHealth();
        }
        if (collision.gameObject.CompareTag("fireball"))
        {
            float damageTaken = FindAnyObjectByType<fireBall>().GetDamage();
            Health -= damageTaken;
            ChangeHealth();
        }
    }
}
