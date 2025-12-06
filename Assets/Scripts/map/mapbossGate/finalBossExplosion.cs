using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

public class finalBossExplosion : MonoBehaviour
{
    [Header("Light Settings")]
    public Light2D spotLight;
    public float flashDuration = 0.3f;   // thời gian bung sáng
    public float fadeDuration = 0.2f;    // thời gian fade tắt
    public float maxIntensity = 5f;
    public float maxRadius = 12f;

    [Header("Sound")]
    public AudioSource explosionSound;

    [Header("Scene")]
    public string nextSceneName;

    private bool triggered = false;
    private bool flashing = false;
    private bool fading = false;

    private float timer = 0f;
    private float initialIntensity;
    private float initialRadius;

    private void Start()
    {
        initialIntensity = spotLight.intensity;
        initialRadius = spotLight.pointLightOuterRadius;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (triggered) return;
        if (other.CompareTag("Player"))
        {
            triggered = true;
            flashing = true;
            timer = 0f;

            if (explosionSound != null)
                explosionSound.Play();
        }
    }

    private void Update()
    {
        if (!triggered) return;

        // --- FLASH PHASE ---
        if (flashing)
        {
            timer += Time.deltaTime;
            float t = timer / flashDuration;

            spotLight.intensity = Mathf.Lerp(initialIntensity, maxIntensity, t);
            spotLight.pointLightOuterRadius = Mathf.Lerp(initialRadius, maxRadius, t);

            if (timer >= flashDuration)
            {
                flashing = false;
                fading = true;
                timer = 0f;
            }
            return;
        }

        if (fading)
        {
            ChangeScene();
        }
        //// --- FADE PHASE ---
        //if (fading)
        //{
        //    timer += Time.deltaTime;
        //    float t = timer / fadeDuration;

        //    spotLight.intensity = Mathf.Lerp(maxIntensity, 0f, t);
        //    spotLight.pointLightOuterRadius = Mathf.Lerp(maxRadius, 0f, t);

        //    if (timer >= fadeDuration)
        //    {
        //        fading = false;

        //        // Chờ sound xong rồi đổi scene
        //        float delay = explosionSound != null ? explosionSound.clip.length : 0f;
        //        Invoke(nameof(ChangeScene), delay);
        //    }
        //}
    }

    private void ChangeScene()
    {
        SceneManager.LoadScene(nextSceneName);
    }
}
