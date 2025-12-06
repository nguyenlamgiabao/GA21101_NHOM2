using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class NextScene_WhenTriggerEnter : MonoBehaviour
{
    public string SceneName;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            CoinUIManager.instance.OnLevelComplete();
            FindObjectOfType<PlayerHealth>().OnLevelComplete();
            NextSceneHolder.nextSceneName = SceneName;
            SceneManager.LoadScene("RestScene");
            //SceneManager.LoadScene(SceneName);

        }
    }


    public void OnSceneCompleted()
    {
        
    }
}
