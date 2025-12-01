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
    private float FillAmountRising = 0f;
    public AudioClip ElectricExplosionSound;

    private Animator Animator;

    public GameObject objToTurnOn;
    private void Start()
    {
        Animator = GetComponent<Animator>();
        Health = MaxHealth;
    }
    private void Update()
    {
        if (FillAmountRising < 1f)
        {
            FillAmountRising += Time.deltaTime;
            if (FillAmountRising > 1f)
            {
                FillAmountRising = 1f;
            }
            if (HealthBarImage != null)
            {
                HealthBarImage.fillAmount = FillAmountRising;
            }
        }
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
        if (Health <= 0f)
        {
            objToTurnOn.SetActive(true);
            Dead();
        }
        ChangeFillAmount();
    }
    void ChangeFillAmount()
    {
        if (FillAmountRising >= 1f)
        {
            HealthBarImage.fillAmount = Health / MaxHealth;
        }
    }
    void Dead()
    {
        Animator.SetTrigger("dead");
        Destroy(gameObject, 1f);
    }
    public bool GetDeadStatus()
    {
        return Health == 0;
    }
    public void PlayElectricExplosionSound()
    {
        FindObjectOfType<Audio_Management>().Play_VFX_Sound(ElectricExplosionSound, 1f);
    }
}
