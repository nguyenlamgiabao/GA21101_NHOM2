using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Turtorial : MonoBehaviour
{
    [Header("Settings")]
    public TextMeshProUGUI textObject;      // UI Text (hoặc Panel) sẽ hiện lên
    public float showDuration = 2f;    // thời gian chữ tồn tại
    public float showDurationNow;
    public KeyCode keyToPress;

    private bool canPress = false;

    public string text;

    public GameObject objectToTurnOn;
    public GameObject ObjectToTurnOff;

    void Start()
    {
        
    }
    public string getText()
    {
        return text;
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            
            textObject.text = getText();
            showDurationNow = showDuration;
            
            canPress = true;
        }
    }


    void Update()
    {
        if (showDurationNow > 0f)
        {
            showDurationNow -= Time.deltaTime;
        }
        if (showDurationNow <= 0f)
        {
            HideText();
            HideObject();
        }
    }

    void HideText()
    {
        if (textObject != null)
            textObject.text = "";
    }
    void HideObject()
    {
        if (canPress)
        {
            HideText();
            if (objectToTurnOn != null)
            {
                objectToTurnOn.SetActive(true);
            }
            if (ObjectToTurnOff != null)
            {
                ObjectToTurnOff.SetActive(false);
            }
            gameObject.SetActive(false); // tắt chính nó
        }
    }
}
