using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class StatPlayer : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] public TextMeshProUGUI healthText;
    [SerializeField] public TextMeshProUGUI DefenceText;
    [SerializeField] public TextMeshProUGUI DamageText;

    [Header("Base Stats")]
    public float WeaponDamage;
    public float ArmorAmount;
    public float HealthAmount;
    void Start()
    {
        UpdateHealthUI();
    }

    void Update()
    {
        // luôn cập nhật UI (hoặc bạn có thể gọi khi TakeDamage)
        UpdateHealthUI();
        UpdateDefenceUI();
        UpdateAttackUI();
    }

    public void UpdateHealthUI()
    {
        healthText.text = "" + FindObjectOfType<PlayerHealth>().GetHealth().ToString("F0");
    }
    public void UpdateDefenceUI()
    {
        DefenceText.text = "" + FindObjectOfType<PlayerDenfence>().GetPlayerDefence().ToString("F0");
    }
    public void UpdateAttackUI()
    {
        DamageText.text = "" + FindObjectOfType<PlayerAttack>().GetAttack1Damage().ToString("F0");
    }



    public float GetDamageWeapon()
    {
        return WeaponDamage;
    }
    public float GetArmorAmount()
    {
        return ArmorAmount;
    }
    public float GetHealthAmount()
    {
        return HealthAmount;
    }
    public void SetWeaponDamage(float WeaponDamage)
    {
        this.WeaponDamage += WeaponDamage;
    }
    public void SetArmorAmount(float ArmorAmount)
    {
        this.ArmorAmount += ArmorAmount;
    }
    public void SetHealthAmount(float HealthAmount)
    {
        this.HealthAmount += HealthAmount;
    }
}
