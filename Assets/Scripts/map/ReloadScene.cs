using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ReloadScene : MonoBehaviour
{
    public void OnClickPlayAgain()
    {
        // Reset máu
        FindObjectOfType<PlayerHealth>().OnPlayerReTry();

        // Reset coin của màn hiện tại
        CoinUIManager.instance.OnPlayerRetry();
        FindAnyObjectByType<PlayerStatsData>().ResetData();

        // Load lại scene hiện tại
        //SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        SceneManager.LoadScene("Map1_2");
    }
}
