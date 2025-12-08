using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ranDomLightning : MonoBehaviour
{
    [Header("Spawn Settings")]
    public float pointA = -5f;      // X điểm A
    public float pointB = 5f;       // X điểm B
    public float yPos = 0f;         // Trục Y cố định
    public GameObject prefab;       // Prefab cần spawn
    public float spawnInterval = 2f; // Thời gian giữa các lần spawn
    public int maxSpawnCount = 10999999;  // Giới hạn spawn

    private int currentSpawn = 0;
    private float timer = 0f;

    void Update()
    {
        if (currentSpawn >= maxSpawnCount) return;

        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            timer = 0f;
            SpawnPrefab();
            currentSpawn++;
        }
    }

    void SpawnPrefab()
    {
        float minX = Mathf.Min(pointA, pointB);
        float maxX = Mathf.Max(pointA, pointB);
        float x = Random.Range(minX, maxX);
        Vector3 spawnPos = new Vector3(x, yPos, 0);
        Instantiate(prefab, spawnPos, Quaternion.identity);
    }

    // Gizmos để debug trực quan trong Scene
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawSphere(new Vector3(pointA, yPos, 0), 0.2f);
        Gizmos.color = Color.blue;
        Gizmos.DrawSphere(new Vector3(pointB, yPos, 0), 0.2f);
        Gizmos.color = Color.green;
        Gizmos.DrawLine(new Vector3(pointA, yPos, 0), new Vector3(pointB, yPos, 0));
    }
}
