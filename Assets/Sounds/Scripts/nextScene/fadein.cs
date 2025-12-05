using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class fadein : MonoBehaviour
{
    [SerializeField] private CanvasGroup fadeImage; // Ảnh đen phủ full màn hình
    [SerializeField] private float fadeDuration = 1.5f; // Thời gian fade in

    private float timer = 0f;
    private bool isFading = true;

    void Start()
    {
        float t = Mathf.Clamp01(timer / fadeDuration);
        fadeImage.alpha = Mathf.Lerp(1f, 0f, t);
    }

    void Update()
    {
        if (!isFading || fadeImage == null) return;

        timer += Time.deltaTime;

        float t = Mathf.Clamp01(timer / fadeDuration);
        fadeImage.alpha = Mathf.Lerp(1f, 0f, t);

        if (t <= 0f)
            isFading = false;
    }
}
