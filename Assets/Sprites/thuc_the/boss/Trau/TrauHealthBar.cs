using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class TrauHealthBar : MonoBehaviour
{
    public float Health;
    public float MaxHealth;
    public float FillAmount;
    public Image HealthBarImage;

    public float FillAmountRising = 0f;
    private void Update()
    {
        if (FillAmountRising < 1f)
        {
            FillAmountRising += Time.deltaTime;
            if (FillAmountRising > 1f)
            {
                FillAmountRising = 1f;
            }
            HealthBarImage.fillAmount = FillAmountRising;
        }
    }
    public void SetHealth(float Health)
    {
        this.Health = Health;
    }
    public void SetMaxHealth(float MaxHealth)
    {
        this.MaxHealth = MaxHealth;
    }
    public void SetFillAmount()
    {
        if (HealthBarImage != null && FillAmountRising >= 1f)
        {
            HealthBarImage.fillAmount = Health / MaxHealth;
        }
    }
}
