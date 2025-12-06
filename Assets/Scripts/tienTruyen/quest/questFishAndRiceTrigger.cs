using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class questFishAndRiceTrigger : MonoBehaviour
{
    public fishAndRiceQuest questManager;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            questManager.StartQuest();
            gameObject.SetActive(false); // trigger chỉ dùng 1 lần
        }
    }
}
