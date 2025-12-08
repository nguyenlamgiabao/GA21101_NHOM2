using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CoinUIManager : MonoBehaviour
{
    public static CoinUIManager instance;

    public RectTransform coinUIPosition;
    public TextMeshProUGUI coinText;

    private int currentCoins = 0;
    private int pendingValue = 0;
    private bool animating = false;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        // Update UI ngay khi scene load
        coinText.text = GetTotal().ToString();
    }

    // Nhận coin (value do coin bay vào truyền vào)
    public void AddCoinValue(int value)
    {
        pendingValue += value;

        if (!animating)
            StartCoroutine(AnimateCoins());
    }

    IEnumerator AnimateCoins()
    {
        animating = true;

        while (pendingValue > 0)
        {
            pendingValue--;
            currentCoins++;

            // Cập nhật UI theo tổng tiền thực tế
            coinText.text = GetTotal().ToString();

            yield return new WaitForSeconds(0.02f);
        }

        animating = false;
    }

    public void NotifyCoinArrived()
    {

    }

    public int GetCurrentCoin()
    {
        return currentCoins;
    }

    // Qua màn → cộng currentCoins vào prevCoins
    public void OnLevelComplete()
    {
        GameData.prevCoins += currentCoins;
        currentCoins = 0;

        coinText.text = GetTotal().ToString();
    }

    // Retry → chỉ reset coin của màn hiện tại
    public void OnPlayerRetry()
    {
        currentCoins = 0;

        coinText.text = GetTotal().ToString();
    }

    public bool SpendCoinsPublic(int amount)
    {
        int total = GetTotal();
        if (amount > total) return false;

        if (GameData.prevCoins >= amount)
        {
            GameData.prevCoins -= amount;
        }
        else
        {
            amount -= GameData.prevCoins;
            GameData.prevCoins = 0;
            currentCoins -= amount;
        }

        coinText.text = GetTotal().ToString();
        PlayerStatsData.instance.coins = GetTotal();
        PlayerStatsData.instance.Save();
        return true;
    }


    public int GetTotal()
    {
        return GameData.prevCoins + currentCoins;
    }
}
