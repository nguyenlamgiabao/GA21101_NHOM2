using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScreenShake : MonoBehaviour
{
    public static ScreenShake Instance;

    // Rung nhẹ & ngắn
    private float duration = 0.15f;
    private float magnitude = 0.1f;

    Vector3 originalPos;
    Coroutine shaking;

    void Awake()
    {
        Instance = this;
        originalPos = transform.localPosition;
    }

    public void Shake()
    {
        if (shaking != null) StopCoroutine(shaking);
        shaking = StartCoroutine(DoShake());
    }

    IEnumerator DoShake()
    {
        float t = 0f;
        while (t < duration)
        {
            float x = Random.Range(-1f, 1f) * magnitude;
            float y = Random.Range(-1f, 1f) * magnitude;

            transform.localPosition = originalPos + new Vector3(x, y, 0);
            t += Time.deltaTime;
            yield return null;
        }

        transform.localPosition = originalPos;
    }

    public void ShakeCustom(float customDuration, float customMagnitude)
    {
        if (shaking != null) StopCoroutine(shaking);
        shaking = StartCoroutine(DoShakeCustom(customDuration, customMagnitude));
    }

    IEnumerator DoShakeCustom(float dur, float mag)
    {
        float t = 0f;
        while (t < dur)
        {
            float x = Random.Range(-1f, 1f) * mag;
            float y = Random.Range(-1f, 1f) * mag;

            transform.localPosition = originalPos + new Vector3(x, y, 0);
            t += Time.deltaTime;
            yield return null;
        }

        transform.localPosition = originalPos;
    }
}
