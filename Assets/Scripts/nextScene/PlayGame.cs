using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayGame : MonoBehaviour
{
    public string SceneName;
    private SceneManager sceneManager;

    public void SceneMenu()
    {
        SceneManager.LoadScene("Menu");
        Time.timeScale = 1f;
    }

    public void NewGame()
    {
        // Reset stats và load scene
        PlayerStatsData.instance.health = 2000;
        PlayerStatsData.instance.isNewGame = true;
        PlayerStatsData.instance.Save();

        SceneManager.LoadScene("SceneMoDau");

    }


    public void QuitGame()
    {
        Application.Quit();
    }
}
