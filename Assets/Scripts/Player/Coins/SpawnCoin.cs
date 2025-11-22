using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEditor.PlayerSettings;

public class SpawnCoin : MonoBehaviour
{
    public GameObject coinPrefab;

    public void SpawnCoins(Vector3 pos, int totalValue)
    {
        // spawn hiệu ứng coin (0–5 đồng max)
        int coinVisual = Mathf.Clamp(Random.Range(2, 6), 2, 5);

        for (int i = 0; i < coinVisual; i++)
        {
            Vector3 dropPos = pos + new Vector3(Random.Range(-0.5f, 0.5f), -0.3f, 0);
            Instantiate(coinPrefab, dropPos, Quaternion.identity);
        }

        // giá trị thật
        CoinUIManager.instance.AddCoinValue(totalValue);
    }
}
