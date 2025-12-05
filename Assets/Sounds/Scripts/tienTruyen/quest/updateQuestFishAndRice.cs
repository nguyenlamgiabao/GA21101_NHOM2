using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class updateQuestFishAndRice : MonoBehaviour
{
    [Header("0 = Fish, 1 = Rice")]
    public int type = 0; // 0: cá, 1: lúa

    public fishAndRiceQuest questManager;
    private void Start()
    {
        questManager = FindAnyObjectByType<fishAndRiceQuest>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (type == 0)
                questManager.CollectFish();
            else if (type == 1)
                questManager.CollectRice();

            Destroy(gameObject);
        }
    }
}
