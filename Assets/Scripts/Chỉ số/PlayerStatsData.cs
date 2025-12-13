using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerStatsData : MonoBehaviour
{
    public static PlayerStatsData instance;

    public bool isNewGame = true;   // lần đầu chơi -> true, qua scene khác -> false

    [Header("Chỉ số điểm của người chơi")]
    public int indexHealth;
    public int indexDefence;
    public int indexDamage;

    [Header("Chỉ số người chơi")]
    public float health;
    public float armor;
    public float weaponDamage;

    public float maxHealth;

    [Header("Chi phí nâng cấp")]
    public int costHealth;
    public int costDefence;
    public int costDamage;

    [Header("Tiền của người chơi")]
    public int coins;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            //Load();
        }
        else
        {
            Destroy(gameObject);
        }
        if (SceneManager.GetActiveScene().name == "Layout")
        {
            ResetData();
        }
    }

    public void ResetData()
    {
        indexHealth = 0;
        indexDefence = 0;
        indexDamage = 0;

        health = 2000f;
        weaponDamage = 0f;
        armor = 0f;
        maxHealth = 2000f;

        costHealth = 20;
        costDefence = 20;
        costDamage = 20;

        coins = 0;
        isNewGame = true;

        Save();
    }

    public void Save()
    {
        PlayerPrefs.SetInt("indexHealth", indexHealth);
        PlayerPrefs.SetInt("indexDefence", indexDefence);
        PlayerPrefs.SetInt("indexDamage", indexDamage);

        PlayerPrefs.SetFloat("health", health);
        PlayerPrefs.SetFloat("armor", armor);
        PlayerPrefs.SetFloat("weaponDamage", weaponDamage);

        PlayerPrefs.SetFloat("maxHealth", maxHealth);

        PlayerPrefs.SetInt("costHealth", costHealth);
        PlayerPrefs.SetInt("costDefence", costDefence);
        PlayerPrefs.SetInt("costDamage", costDamage);

        PlayerPrefs.SetInt("coins", coins);

        PlayerPrefs.Save();
    }

    public void Load()
    {
        indexHealth = PlayerPrefs.GetInt("indexHealth", 0);
        indexDefence = PlayerPrefs.GetInt("indexDefence", 0);
        indexDamage = PlayerPrefs.GetInt("indexDamage", 0);

        health = PlayerPrefs.GetFloat("health", 2000);
        armor = PlayerPrefs.GetFloat("armor", 0);
        weaponDamage = PlayerPrefs.GetFloat("weaponDamage", 0);

        maxHealth = PlayerPrefs.GetFloat("maxHealth", 2000);

        costHealth = PlayerPrefs.GetInt("costHealth", 20);
        costDefence = PlayerPrefs.GetInt("costDefence", 20);
        costDamage = PlayerPrefs.GetInt("costDamage", 20);

        coins = PlayerPrefs.GetInt("coins", 0);
    }
}