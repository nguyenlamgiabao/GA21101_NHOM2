using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HintMap12 : MonoBehaviour
{
    [TextArea]
    public string hintText; // nội dung hướng dẫn

    public GameObject hintUI; // UI hiển thị text
    public TMPro.TextMeshProUGUI hintTMP; // text trong UI

    private void Start()
    {
        if (hintUI != null)
            hintUI.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            hintTMP.text = hintText;
            hintUI.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            hintUI.SetActive(false);
        }
    }
}
