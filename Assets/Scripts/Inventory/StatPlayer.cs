using UnityEngine;
using UnityEngine.UI;
using TMPro;


public class StatPlayer : MonoBehaviour
{
    private PlayerHealth playerHealth;
    //private PlayerDenfence playerDenfence;
    private PlayerAttack playerAttack;

    [Header("UI")]
    [SerializeField] public TextMeshProUGUI healthText;
    [SerializeField] public TextMeshProUGUI DefenceText;
    [SerializeField] public TextMeshProUGUI DamageText;

    [Header("Base Stats")]
    public float Strength = 10f;
    public float WeaponDamage = 3f;
    public float DamageMultiplier = 1f;

    void Start()
    {
        UpdateHealthUI();
    }

    void Update()
    {
        // luôn cập nhật UI (hoặc bạn có thể gọi khi TakeDamage)
        UpdateHealthUI();
        // UpdateDefenceUI();
        UpdateAttackUI();
    }

    public void UpdateHealthUI()
    {
        healthText.text = "" + FindObjectOfType<PlayerHealth>().GetHealth().ToString("F0");
    }
    // public void UpdateDefenceUI() 
    // {
    //     DefenceText.text = "" + FindObjectOfType<PlayerDenfence>().GetHealth().ToString("F0");
    // }
    public void UpdateAttackUI()
    {
        //   DamageText.text = "" + FindObjectOfType<PlayerAttack>().GetHealth().ToString("F0");
    }

    public float GetStatDamageBonus()
    {
        float statBonus = Strength * 0.5f;
        return statBonus + WeaponDamage;
    }

    public float FinalDamage(float baseDamage)
    {
        return (baseDamage + GetStatDamageBonus()) * DamageMultiplier;
    }
}
