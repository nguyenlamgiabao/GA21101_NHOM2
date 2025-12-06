using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class menuLighning : MonoBehaviour
{
    [Header("Light Settings")]
    public Light2D targetLight;
    public float minIntensity = 0.5f;
    public float maxIntensity = 1.5f;
    public float flickerSpeed = 5f;

    [Header("Lightning Settings")]
    public float lightningChance = 0.01f;
    public float lightningIntensity = 3f;
    public float lightningDuration = 0.2f;

    [Header("Audio")]
    public AudioSource audioSource;      // <-- Cho phép gán từ Editor
    public AudioClip lightningSound;

    private bool isLightning = false;

    void Start()
    {
        if (audioSource != null && lightningSound != null)
        {
            audioSource.clip = lightningSound;
        }
    }

    void Update()
    {
        if (targetLight == null) return;

        if (!isLightning && Random.value < lightningChance)
        {
            StartCoroutine(DoLightning());
        }

        if (!isLightning)
        {
            float noise = Mathf.PerlinNoise(Time.time * flickerSpeed, 0f);
            targetLight.intensity = Mathf.Lerp(minIntensity, maxIntensity, noise);
        }
    }

    IEnumerator DoLightning()
    {
        isLightning = true;

        if (audioSource != null && lightningSound != null)
        {
            audioSource.Play();
        }

        float elapsed = 0f;
        while (elapsed < lightningDuration)
        {
            targetLight.intensity = Random.Range(maxIntensity, lightningIntensity);
            elapsed += Time.deltaTime;
            yield return null;
        }

        isLightning = false;
    }
}
