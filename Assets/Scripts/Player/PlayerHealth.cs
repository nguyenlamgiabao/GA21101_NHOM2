using System.Collections;
using System.Collections.Generic;
using UnityEngine;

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
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        // 3. Load máu từ GameData
        if (GameData.CurrentHealth < 0)
        {
            Health = maxHealth;
            GameData.CurrentHealth = maxHealth;
        }
        else
        {
            Health = GameData.CurrentHealth;

            // nếu máu lưu > maxHealth mới → fix
            if (Health > maxHealth)
                Health = maxHealth;
        }

        GetComponent<PlayerHPBar>().SetAmountFill(Health, maxHealth);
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
        if (Health <= 0)
        {
            Player_Death();
        }
    }
    void PlayerUsingHealthBottle()
    {
        animator.SetBool("isHealing", isHealing);
        if (Input.GetKeyDown(KeyCode.F) && rb.velocity == Vector2.zero && !GetComponent<PlayerClimbing>().GetClimbStatus())
        {
            if (Health <= maxHealth && currentHealingCD <= 0 && !GetComponent<PlayerCrouch>().GetCrouchStatus())
            {
                Health += (maxHealth - Health < HealAmount) ? maxHealth - Health : HealAmount;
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

        rb.velocity = Vector2.zero;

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
    public void SetHealth(float health)
    {
        Health += health;
    }

    public void SetPlayerHealth(float Amount)
    {
        Health = Amount;
    }
    public float GetPlayerHealth()
    {
        return maxHealth;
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
