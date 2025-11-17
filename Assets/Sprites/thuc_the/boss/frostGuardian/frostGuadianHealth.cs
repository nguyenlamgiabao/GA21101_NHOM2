using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class frostGuadianHealth : MonoBehaviour
{
    public float Health;
    public float MaxHealth;
    public float FillAmountRising = 0f;
    public Image HealthBar;
    public float DamageTaken;
    private Animator animator;

    public AudioClip DeadSound;
    private void Start()
    {
        animator = GetComponent<Animator>();
        Health = MaxHealth;
    }
    private void Update()
    {
        if (FillAmountRising <= 1f && HealthBar != null)
        {
            FillAmountRising += Time.deltaTime;
            HealthBar.fillAmount = FillAmountRising;
            if (FillAmountRising > 1f)
            {
                FillAmountRising = 1f;
            }
        }
    }

    void TakeDamage()
    {
        Health -= DamageTaken;
        ChangeFillAmount();
        if (Health <= 0f)
        {
            Destroy(gameObject, 1f);
            animator.SetTrigger("dead");
            Destroy(HealthBar, 1.1f);
        }
    }
    void ChangeFillAmount()
    {
        if (FillAmountRising >= 1f && Health > 0f)
        {
            HealthBar.fillAmount = Health / MaxHealth;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("SwordBox"))
        {
            DamageTaken = collision.GetComponentInParent<PlayerAttack>().GetDamage();
            TakeDamage();
        }
        if (collision.gameObject.CompareTag("fireball"))
        {
            DamageTaken = collision.GetComponent<fireBall>().GetDamage();
            TakeDamage();
        }
    }
    public void PlayDeadSound()
    {
        FindObjectOfType<Audio_Management>().Play_VFX_Sound(DeadSound, 1f);
    }
}
