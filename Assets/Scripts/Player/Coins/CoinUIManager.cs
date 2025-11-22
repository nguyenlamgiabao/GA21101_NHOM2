using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CoinUIManager : MonoBehaviour
{
    public static CoinUIManager instance;

    public RectTransform coinUIPosition;
    public TextMeshProUGUI coinText;

    private int currentCoins;

    private int pendingValue; // tổng giá trị cần cộng
    private bool animating = false;

    void Awake() => instance = this;

    public void AddCoinValue(int value)
    {
        pendingValue += value;
        if (!animating) StartCoroutine(AnimateCoins());
    }

    IEnumerator AnimateCoins()
    {
        animating = true;

        while (pendingValue > 0)
        {
            pendingValue--;
            currentCoins++;

            coinText.text = currentCoins.ToString();
            yield return new WaitForSeconds(0.02f);
        }

        animating = false;
    }

    public void NotifyCoinArrived()
    {
        // khi coin animation đến UI thì gọi cộng (1 lần thôi)
        // nhưng actual value đã đặt sẵn → không cộng ở đây
    }
}
