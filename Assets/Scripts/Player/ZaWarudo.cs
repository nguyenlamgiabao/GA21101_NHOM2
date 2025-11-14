using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ZaWarudo : MonoBehaviour
{
    //Header("Settings")]
    public float timeStopDuration = 5f;
    public KeyCode activateKey = KeyCode.Alpha0;

    [Header("Screen Effect")]
    public Image overlay;
    public float flashDuration = 0.1f;   // thời gian chớp
    public float overlayAlpha = 0.3f;    // độ mờ giữ lại

    private bool isTimeStopped = false;
    private float timer = 0f;

    public float TimeStopCD = 60f;
    public float currentTimeStopCD;

    void Update()
    {
        // Hồi chiêu
        if (currentTimeStopCD > 0f)
            currentTimeStopCD -= Time.unscaledDeltaTime;

        // Bật Time Stop
        if (Input.GetKeyDown(activateKey) && !isTimeStopped && currentTimeStopCD <= 0f)
            ActivateTimeStop();

        if (isTimeStopped)
        {
            timer += Time.unscaledDeltaTime;

            // Hết thời gian
            if (timer >= timeStopDuration)
                DeactivateTimeStop();
        }
    }

    void ActivateTimeStop()
    {
        currentTimeStopCD = TimeStopCD;
        isTimeStopped = true;
        timer = 0f;

        Time.timeScale = 0f;

        overlay.gameObject.SetActive(true);
        StartCoroutine(FlashEffect());

        Debug.Log("⚡ ZA WARUDO! Time Stop ON");
    }

    IEnumerator FlashEffect()
    {
        // Chớp sáng lên
        overlay.color = new Color(0.5f, 0.5f, 0.5f, 0.8f);
        yield return new WaitForSecondsRealtime(flashDuration);

        // Giảm về độ mờ nhẹ
        overlay.color = new Color(0.5f, 0.5f, 0.5f, overlayAlpha);
    }

    void DeactivateTimeStop()
    {
        isTimeStopped = false;
        Time.timeScale = 1f;

        overlay.gameObject.SetActive(false);

        Debug.Log("⏳ Time resumes!");
    }
}
