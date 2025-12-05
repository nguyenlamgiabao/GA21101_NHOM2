using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayGame : MonoBehaviour
{
    public string SceneName;
    private SceneManager sceneManager;

    public void PlayTheGame()
    {
        SceneManager.LoadScene(SceneName);
    }

    public void SceneMenu()
    {
        SceneManager.LoadScene("Menu");
        Time.timeScale = 1f;
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
