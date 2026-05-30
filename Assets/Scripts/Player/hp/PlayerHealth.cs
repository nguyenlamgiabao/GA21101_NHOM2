using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] public float Health = 1000f;
    [SerializeField] public float maxHealth;

    [SerializeField] float healingTime = 0f;

    [Header("Healing Bottle")]
    private int HealAmount = 300;
    [SerializeField] private float HealingCD = 60f;
    [SerializeField] private float currentHealingCD;
    private bool isHealing;


    [Header("Player_Dead")]
    public GameObject GameOverUI;
    public AudioClip DeadSound;
    public bool isDead;
    //other
    private Animator animator;
    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    void Start()
    {
        // Nếu là game mới -> đặt máu mặc định
        if (PlayerStatsData.instance.isNewGame)
        {
            maxHealth = 2000;
            Health = 2000;

            // lần sau vào scene khác không bị reset nữa
            PlayerStatsData.instance.isNewGame = false;
            PlayerStatsData.instance.Save();
        }
        else
        {
            // Còn lại thì load từ save
            Health = PlayerStatsData.instance.health;
            maxHealth = PlayerStatsData.instance.maxHealth;

            if (maxHealth < Health)
                maxHealth = PlayerStatsData.instance.maxHealth;

        }

        GetComponent<PlayerHPBar>().SetAmountFill(Health, maxHealth);
    }


    public void ApplySavedHealth(float savedHealth, float SavedMaxHealth)
    {
        maxHealth = SavedMaxHealth;
        Health = savedHealth;
    }

    // Update is called once per frame
    void Update()
    {
        if (isDead) { return; }
        PlayerUsingHealthBottle();
    }
    public void PlayerTakeDamage(float EnemyDamage)
    {

        if (isDead) { return; }
        float DefensePercent = GetComponent<PlayerDenfence>().GetPlayerDefencePerCent();
        float Defense = DefensePercent > 100 ? 100 : DefensePercent;
        Health -= EnemyDamage - Defense * EnemyDamage / 100f;

        GetComponent<PlayerHPBar>().SetAmountFill(Health, maxHealth);
        animator.SetTrigger("Hurt");

        if (SceneManager.GetActiveScene().name != "SceneMoDau") SaveHealth();

        if (Health <= 0)
        {
            Player_Death();
        }
    }

    public void SaveHealth()
    {
        PlayerStatsData.instance.maxHealth = maxHealth;
        PlayerStatsData.instance.health = Health;
        PlayerStatsData.instance.Save();
    }

    void PlayerUsingHealthBottle()
    {
        animator.SetBool("isHealing", isHealing);
        if (Input.GetKeyDown(KeyCode.F) && rb.linearVelocity == Vector2.zero && !GetComponent<PlayerClimbing>().GetClimbStatus())
        {
            if (Health <= maxHealth && currentHealingCD <= 0 && !GetComponent<PlayerCrouch>().GetCrouchStatus())
            {
                Health += (maxHealth - Health < HealAmount) ? maxHealth - Health : HealAmount;
                if (SceneManager.GetActiveScene().name != "SceneMoDau") SaveHealth();
                isHealing = true;
                healingTime = 0.4f;
                currentHealingCD = HealingCD;
                GetComponent<PlayerHPBar>().SetAmountFill(Health, maxHealth);

            }
        }

        if (healingTime > 0f)
        {
            GetComponent<Player>().SetPlayerSpeed(0f);
            healingTime -= Time.deltaTime;
        }
        if (healingTime <= 0f && !GetComponent<PlayerCrouch>().GetCrouchStatus())
        {
            GetComponent<Player>().SetPlayerSpeed(GetComponent<Player>().GetOldSpeed());
            isHealing = false;
        }
        if (currentHealingCD > 0f)
        {
            currentHealingCD -= Time.deltaTime;
        }
    }
    public void Player_Death()
    {
        isDead = true;
        animator.SetBool("isDead", currentHealingCD <= 0f);
        if (GameOverUI != null)
        {
            GameOverUI.SetActive(true);
        }
        FindObjectOfType<Audio_Management>().Play_VFX_Sound(DeadSound, 1);

        rb.linearVelocity = Vector2.zero;

        //gameObject.SetActive(false);

    }
    public bool GetHealingStatus()
    {
        return isHealing;
    }
    public bool GetDeadStatus()
    {
        return isDead;
    }
    public float GetMaxHealth()
    {
        return maxHealth;
    }
    public float GetHealth()
    {
        return Health;
    }
    public void SetHealth(float amount)
    {
        Health = amount;
    }

    public void SetPlayerHealth(float Amount)
    {
        Health = Amount;
    }
    public float GetPlayerHealth()
    {
        return Health;
    }

    public void AddMaxHealth(float amount)
    {
        maxHealth += amount;
        Health += amount; // nếu muốn hồi thêm máu khi tăng
    }

    public void SetGameDataHealth()
    {
        GameData.CurrentHealth = Health;
    }
    public void OnPlayerReTry()
    {
        Health = maxHealth;
        GameData.CurrentHealth = maxHealth;

        GetComponent<PlayerHPBar>().SetAmountFill(Health, maxHealth);
    }
    public void OnLevelComplete()
    {
        GameData.CurrentHealth = Health;
    }
    public float GetGameDataHealth()
    {
        return GameData.CurrentHealth;
    }
}
