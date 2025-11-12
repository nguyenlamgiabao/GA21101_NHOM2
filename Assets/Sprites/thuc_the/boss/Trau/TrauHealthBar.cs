using System.Collections;
using System.Collections.Generic;
using UnityEngine;
//using UnityEngine.UIElements;
using UnityEngine.UI;
public class TrauHealthBar : MonoBehaviour
{
    public float AmountRising = 0;
    float health;
    float maxHealth;
    public Image HealthBarFill;
    public void Start()
    {
        HealthBarFill = FindObjectOfType<Image>();
        
    }
    public void Update()
    {
        AmountRise();
    }
    public void AmountRise()
    {
        
        if (AmountRising <= 1)
        {
            AmountRising += Time.deltaTime;
            HealthBarFill.fillAmount = AmountRising;
        }
    }
    public void SetAmmoutFill()
    {
        if (AmountRising > 1f)
        {
            float fillAmount = health / maxHealth;
            HealthBarFill.fillAmount = fillAmount;
        }
    }
    public void SetHealth(float health)
    {
        this.health = health;
    }
    public void SetMaxHealth(float maxHealth)
    {
        this.maxHealth = maxHealth;
    }
}
