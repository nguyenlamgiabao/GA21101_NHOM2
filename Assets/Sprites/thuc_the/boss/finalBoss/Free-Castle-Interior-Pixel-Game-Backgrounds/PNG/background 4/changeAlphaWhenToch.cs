using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class changeAlphaWhenToch : MonoBehaviour
{
    [Header("Fade Settings")]
    public float fadeAlpha = 0.3f;   // độ mờ khi chạm
    public float fadeSpeed = 5f;     // tốc độ fade
    private SpriteRenderer sr;
    private Color originalColor;
    private bool isPlayerOver = false;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        if (sr != null)
            originalColor = sr.color;
    }

    void Update()
    {
        if (sr == null) return;

        Color targetColor = isPlayerOver
            ? new Color(originalColor.r, originalColor.g, originalColor.b, fadeAlpha)
            : originalColor;

        // Lerp để fade mượt
        sr.color = Color.Lerp(sr.color, targetColor, Time.deltaTime * fadeSpeed);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            isPlayerOver = true;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            isPlayerOver = false;
    }
}
