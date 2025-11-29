using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class menuLighning : MonoBehaviour
{
    [Header("Light Settings")]
    public Light2D targetLight;
    public float minIntensity = 0.5f;  // Cường độ bình thường
    public float maxIntensity = 1.5f;  // Cường độ bình thường
    public float flickerSpeed = 5f;    // Tốc độ nhấp nháy bình thường

    [Header("Lightning Settings")]
    public float lightningChance = 0.01f; // Xác suất mỗi frame có sấm sét
    public float lightningIntensity = 3f; // Cường độ sấm sét
    public float lightningDuration = 0.2f; // Thời gian nhấp nháy sấm sét
    public AudioClip lightningSound;       // Sound sấm sét
    private AudioSource audioSource;

    private bool isLightning = false;

    void Start()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        if (lightningSound != null)
            audioSource.clip = lightningSound;
    }

    void Update()
    {
        if (targetLight == null) return;

        if (!isLightning && Random.value < lightningChance)
        {
            // Bắt đầu sấm sét
            StartCoroutine(DoLightning());
        }

        if (!isLightning)
        {
            // Nhấp nháy bình thường
            float noise = Mathf.PerlinNoise(Time.time * flickerSpeed, 0f);
            targetLight.intensity = Mathf.Lerp(minIntensity, maxIntensity, noise);
        }
    }

    IEnumerator DoLightning()
    {
        isLightning = true;

        // Phát sound
        if (lightningSound != null)
            audioSource.Play();

        float elapsed = 0f;
        while (elapsed < lightningDuration)
        {
            // Nhấp nháy mạnh
            targetLight.intensity = Random.Range(maxIntensity, lightningIntensity);
            elapsed += Time.deltaTime;
            yield return null;
        }

        isLightning = false;
    }
}
