using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class turnOnObjWhenTouch : MonoBehaviour
{
    public GameObject loadingUI;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && loadingUI)
        {
            loadingUI.SetActive(true);
        }
    }
}
