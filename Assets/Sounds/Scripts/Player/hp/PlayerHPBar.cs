using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHPBar : MonoBehaviour
{
    public Image HealthBarImage;
    public void SetAmountFill(float Health, float MaxHealth)
    {
        if (HealthBarImage != null)
        {
            HealthBarImage.fillAmount = Health / MaxHealth;
        }
    }
}
