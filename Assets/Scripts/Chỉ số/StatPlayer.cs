using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class StatPlayer : MonoBehaviour
{
    // private static StatPlayer instance;

    [Header("UI")]
    [SerializeField] public TextMeshProUGUI healthText;
    [SerializeField] public TextMeshProUGUI DefenceText;
    [SerializeField] public TextMeshProUGUI DamageText;

    [Header("Base Stats")]
    public float HealthAmount;
    public float WeaponDamage;
    public float ArmorAmount;
    private object healthIndexBar;

    // private void Awake()
    // {
    //     if (instance == null)
    //     {
    //         instance = this;
    //         DontDestroyOnLoad(gameObject);
    //         TextMeshProUGUI healthText;
    //         TextMeshProUGUI DefenceText;
    //         TextMeshProUGUI DamageText;
    //     }
    //     else
    //     {
    //         Destroy(gameObject);
    //     }
    // }


    void Start()
    {
        var data = PlayerStatsData.instance;

        // Update stat từ save
        HealthAmount = data.health;
        ArmorAmount = data.armor;
        WeaponDamage = data.weaponDamage;

        // 🔥 Áp dụng lên PlayerHealth
        PlayerHealth ph = FindObjectOfType<PlayerHealth>();
        ph.ApplySavedHealth(data.health);
    }

    void Update()
    {
        // luôn cập nhật UI (hoặc bạn có thể gọi khi TakeDamage)
        UpdateHealthUI();
        UpdateDefenceUI();
        UpdateAttackUI();
    }

    public void UpdateUI()
    {
        UpdateHealthUI();
        UpdateDefenceUI();
        UpdateAttackUI();
    }

    public void UpdateHealthUI()
    {
        healthText.text = "" + FindObjectOfType<PlayerHealth>().GetPlayerHealth().ToString("F0");
    }
    public void UpdateDefenceUI()
    {
        DefenceText.text = "" + FindObjectOfType<PlayerDenfence>().GetPlayerDefence().ToString("F0");
    }
    public void UpdateAttackUI()
    {
        DamageText.text = "" + FindObjectOfType<PlayerAttack>().GetAttack1Damage().ToString("F0");
    }

    public float GetHealthAmount()
    {
        return HealthAmount;
    }
    public float GetDamageWeapon()
    {
        return WeaponDamage;
    }
    public float GetArmorAmount()
    {
        return ArmorAmount;
    }
    public void SetHealthAmount(float HealthAmount)
    {
        this.HealthAmount += HealthAmount;
    }
    public void SetWeaponDamage(float WeaponDamage)
    {
        this.WeaponDamage += WeaponDamage;
    }
    public void SetArmorAmount(float ArmorAmount)
    {
        this.ArmorAmount += ArmorAmount;
    }

    public void IncreaseStatHealth()
    {
        HealthAmount += 200;    // tăng chỉ số
        PlayerStatsData.instance.health = HealthAmount;
        PlayerStatsData.instance.Save();
    }


    public void IncreaseStatDefence()
    {
        HealthAmount += 50;
        ArmorAmount += 30f;
    }
    public void IncreaseStatDamage()
    {
        WeaponDamage += 20f;
    }
}
