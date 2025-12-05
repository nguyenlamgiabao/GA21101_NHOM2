using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CloudSpawner : MonoBehaviour
{
    [Header("Cloud Settings")]
    public GameObject[] cloudPrefabs;
    public float spawnInterval = 2f;
    public float moveSpeed = 2f;

    [Header("Direction")]
    public int direction = -1;

    [Header("Destroy Point")]
    public Transform destroyPoint;  // gameobject destroy

    float timer;

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            SpawnCloud();
            timer = 0f;
        }
    }

    void SpawnCloud()
    {
        GameObject prefab = GetWeightedCloud();

        GameObject cloud = Instantiate(prefab, transform.position, Quaternion.identity);

        // Lấy script có sẵn trên prefab
        CloudMover mover = cloud.GetComponent<CloudMover>();

        //mover.speed = moveSpeed;
        mover.dir = direction;
        mover.destroyPointX = destroyPoint.position.x;
    }

    GameObject GetWeightedCloud()
    {
        int totalWeight = 0;
        for (int i = 0; i < cloudPrefabs.Length; i++)
            totalWeight += (cloudPrefabs.Length - i);

        int rand = Random.Range(0, totalWeight);
        int cumulative = 0;

        for (int i = 0; i < cloudPrefabs.Length; i++)
        {
            cumulative += (cloudPrefabs.Length - i);
            if (rand < cumulative)
                return cloudPrefabs[i];
        }

        return cloudPrefabs[0];

    }
}
