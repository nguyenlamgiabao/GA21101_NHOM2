using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class firefly : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 2f;
    public Vector2 minBounds;
    public Vector2 maxBounds;
    public float reachThreshold = 0.1f;

    [Header("Spotlight / Firefly Settings")]
    public Light2D spotLight2D;
    public float minIntensity = 0.5f;
    public float maxIntensity = 1.5f;
    public float flickerSpeed = 5f;      // Tốc độ nhấp nháy

    private Vector2 targetPosition;

    void Start()
    {
        ChooseNewTarget();
    }

    void Update()
    {
        // Di chuyển về target
        transform.position = Vector2.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);

        // Nếu đã tới target, chọn điểm mới
        if (Vector2.Distance(transform.position, targetPosition) < reachThreshold)
        {
            ChooseNewTarget();
        }

        // Flicker spotlight
        if (spotLight2D != null)
        {
            float noise = Mathf.PerlinNoise(Time.time * flickerSpeed, 0f); // PerlinNoise mượt hơn Random
            spotLight2D.intensity = Mathf.Lerp(minIntensity, maxIntensity, noise);
        }
    }

    void ChooseNewTarget()
    {
        float x = Random.Range(minBounds.x, maxBounds.x);
        float y = Random.Range(minBounds.y, maxBounds.y);
        targetPosition = new Vector2(x, y);
    }
}
