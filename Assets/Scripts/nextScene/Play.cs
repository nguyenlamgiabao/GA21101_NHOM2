using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class Play : MonoBehaviour
{

    public string sceneName;
    public void OnClickPlayButton()
    {
        SceneManager.LoadScene(sceneName);
    }
}
