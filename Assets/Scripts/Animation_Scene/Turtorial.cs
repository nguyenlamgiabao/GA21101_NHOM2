using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Turtorial : MonoBehaviour
{
    [Header("Settings")]
    public GameObject textObject;      // UI Text (hoặc Panel) sẽ hiện lên
    public float showDuration = 2f;    // thời gian chữ tồn tại
    public float showDurationNow;
    public KeyCode keyToPress;

    [Header("Object to Disable")]
    public GameObject objectToDisable; // object sẽ bị tắt sau khi ấn phím

    private bool canPress = false;

    void Start()
    {
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (textObject != null)
            {
                textObject.SetActive(true);
                showDurationNow = showDuration;
            }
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
        }
        if (canPress && Input.GetKeyDown(keyToPress))
        {
            if (objectToDisable != null)
                objectToDisable.SetActive(false);

            gameObject.SetActive(false); // tắt chính nó
        }
    }

    void HideText()
    {
        if (textObject != null)
            textObject.SetActive(false);
    }
}
