using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AddStat : MonoBehaviour
{
    public IndexBarHealth indexBarHealth;
    public IndexBarDefence indexBarDefence;
    public IndexBarDamage indexBarDamage;

    public StatPlayer statPlayer;

    public TextMeshProUGUI coinHealthText;
    public TextMeshProUGUI coinDefenceText;
    public TextMeshProUGUI coinDamageText;

    [Header("Upgrade Cost")]
    public int costHealth = 20;
    public int costDefence = 20;
    public int costDamage = 20;

    public int costIncrease = 15;

    void Start()
    {
        // hiển thị giá ban đầu
        coinHealthText.text = costHealth.ToString();
        coinDefenceText.text = costDefence.ToString();
        coinDamageText.text = costDamage.ToString();

        LoadData();
    }

    // ------------------ HEALTH ------------------ //
    public void IncreaseStatHealth()
    {
        if (!CanUpgradeHealth(costHealth)) return;

        SpendCoins(costHealth);
        statPlayer.IncreaseStatHealth();
        indexBarHealth.Increase();

        FindObjectOfType<PlayerHealth>().AddMaxHealth(200f);

        costHealth += costIncrease;
        coinHealthText.text = costHealth.ToString();

        // SAVE DATA
        PlayerStatsData.instance.indexHealth = indexBarHealth.currentValue;
        PlayerStatsData.instance.health = statPlayer.HealthAmount;
        PlayerStatsData.instance.maxHealth = statPlayer.MaxHealth;

        PlayerStatsData.instance.armor = statPlayer.ArmorAmount;
        PlayerStatsData.instance.costHealth = costHealth;
        PlayerStatsData.instance.coins = CoinUIManager.instance.GetTotal();

        PlayerStatsData.instance.maxHealth = FindObjectOfType<PlayerHealth>().maxHealth;

        PlayerStatsData.instance.Save();

        Debug.Log("Upgrade Health thành công!");
    }


    // ------------------ DEFENCE ------------------ //
    public void IncreaseStatDefence()
    {
        if (!CanUpgradeDefence(costDefence)) return;

        SpendCoins(costDefence);
        statPlayer.IncreaseStatDefence();
        indexBarDefence.Increase();

        costDefence += costIncrease;
        coinDefenceText.text = costDefence.ToString();

        // SAVE DATA
        PlayerStatsData.instance.indexDefence = indexBarDefence.currentValue;
        PlayerStatsData.instance.health = statPlayer.HealthAmount;
        PlayerStatsData.instance.maxHealth = statPlayer.MaxHealth;

        PlayerStatsData.instance.armor = statPlayer.ArmorAmount;
        PlayerStatsData.instance.costDefence = costDefence;
        PlayerStatsData.instance.coins = CoinUIManager.instance.GetTotal();
        PlayerStatsData.instance.maxHealth = FindObjectOfType<PlayerHealth>().maxHealth;

        PlayerStatsData.instance.Save();

        Debug.Log("Upgrade Defence thành công!");
    }

    // ------------------ DAMAGE ------------------ //
    public void IncreaseStatDamage()
    {
        if (!CanUpgradeDamage(costDamage)) return;

        SpendCoins(costDamage);
        statPlayer.IncreaseStatDamage();
        indexBarDamage.Increase();

        costDamage += costIncrease;
        coinDamageText.text = costDamage.ToString();

        // SAVE DATA
        PlayerStatsData.instance.indexDamage = indexBarDamage.currentValue;
        PlayerStatsData.instance.weaponDamage = statPlayer.WeaponDamage;
        PlayerStatsData.instance.costDamage = costDamage;
        PlayerStatsData.instance.coins = CoinUIManager.instance.GetTotal();
        PlayerStatsData.instance.Save();
        Debug.Log("Upgrade Damage thành công!");
    }

    // ------------------ CHECK ------------------ //
    private bool CanUpgradeHealth(int cost)
    {
        if (indexBarHealth.currentValue >= indexBarHealth.maxValue)
        {
            Debug.Log("Đã max điểm!");
            return false;
        }

        if (CoinUIManager.instance.GetTotal() < cost)
        {
            Debug.Log("Không đủ tiền!");
            return false;
        }

        return true;
    }

    private bool CanUpgradeDefence(int cost)
    {
        if (indexBarDefence.currentValue >= indexBarDefence.maxValue)
        {
            Debug.Log("Đã max điểm!");
            return false;
        }

        if (CoinUIManager.instance.GetTotal() < cost)
        {
            Debug.Log("Không đủ tiền!");
            return false;
        }

        return true;
    }

    private bool CanUpgradeDamage(int cost)
    {
        if (indexBarDamage.currentValue >= indexBarDamage.maxValue)
        {
            Debug.Log("Đã max điểm!");
            return false;
        }

        if (CoinUIManager.instance.GetTotal() < cost)
        {
            Debug.Log("Không đủ tiền!");
            return false;
        }

        return true;
    }

    // ------------------ TRỪ TIỀN ------------------ //
    private void SpendCoins(int amount)
    {
        int total = GameData.prevCoins + CoinUIManager.instance.GetCurrentCoin();

        if (amount > total)
            return;

        if (GameData.prevCoins >= amount)
        {
            GameData.prevCoins -= amount;
        }
        else
        {
            amount -= GameData.prevCoins;
            GameData.prevCoins = 0;

            int cur = CoinUIManager.instance.GetCurrentCoin();
            cur -= amount;

            typeof(CoinUIManager)
                .GetField("currentCoins", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                .SetValue(CoinUIManager.instance, cur);
        }

        CoinUIManager.instance.coinText.text = CoinUIManager.instance.GetTotal().ToString();
    }

    public void LoadData()
    {
        var data = PlayerStatsData.instance;

        // ------- Load cost -------
        costHealth = data.costHealth;
        costDefence = data.costDefence;
        costDamage = data.costDamage;

        coinHealthText.text = costHealth.ToString();
        coinDefenceText.text = costDefence.ToString();
        coinDamageText.text = costDamage.ToString();

        // ------- Load Index -------
        indexBarHealth.currentValue = data.indexHealth;
        indexBarHealth.Refresh();

        indexBarDefence.currentValue = data.indexDefence;
        indexBarDefence.Refresh();

        indexBarDamage.currentValue = data.indexDamage;
        indexBarDamage.Refresh();

        // ------- Load Stat -------
        statPlayer.MaxHealth = data.maxHealth;
        statPlayer.HealthAmount = data.health;
        statPlayer.ArmorAmount = data.armor;
        statPlayer.WeaponDamage = data.weaponDamage;

        statPlayer.UpdateUI();
    }


}
