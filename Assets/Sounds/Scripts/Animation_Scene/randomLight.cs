using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class randomLight : MonoBehaviour
{
    [Header("Light Settings")]
    public Light2D targetLight;          
    public float minIntensity = 0.5f;  // Cường độ nhỏ nhất
    public float maxIntensity = 1.5f;  // Cường độ lớn nhất
    public float flickerSpeed = 5f;    // Tốc độ nhấp nháy

    void Update()
    {
        if (targetLight != null)
        {
            // Dùng PerlinNoise để nhấp nháy mượt hơn
            float noise = Mathf.PerlinNoise(Time.time * flickerSpeed, 0f);
            targetLight.intensity = Mathf.Lerp(minIntensity, maxIntensity, noise);
        }
    }
}
