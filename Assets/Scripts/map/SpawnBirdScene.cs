using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnBirdScene : MonoBehaviour
{
    [Header("Spawn Prefabs")]
    public GameObject[] prefabs;

    [Header("Spawn Range")]
    public float minY = -2f;
    public float maxY = 2f;

    [Header("Spawn Settings")]
    public float spawnRate = 1f;
    public float moveSpeed = 3f;

    [Header("Scale Random")]
    public float minScale = 0.5f;
    public float maxScale = 1.5f;

    private float timer;

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnRate)
        {
            SpawnObject();
            timer = 0f;
        }
    }

    void SpawnObject()
    {
        GameObject obj = Instantiate(
            prefabs[Random.Range(0, prefabs.Length)],
            new Vector3(transform.position.x, Random.Range(minY, maxY), 0f),
            Quaternion.identity
        );

        // RANDOM SCALE
        float scale = Random.Range(minScale, maxScale);
        obj.transform.localScale = new Vector3(scale, scale, 1f);

        //  Rigidbody nếu thiếu
        Rigidbody2D rb = obj.GetComponent<Rigidbody2D>();
        if (rb == null)
        {
            rb = obj.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0;
            rb.freezeRotation = true;
        }

        // bay sang trái
        rb.linearVelocity = new Vector2(-moveSpeed, 0);

    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(new Vector3(transform.position.x, minY), new Vector3(transform.position.x, maxY));
        Gizmos.DrawSphere(new Vector3(transform.position.x, minY), 0.1f);
        Gizmos.DrawSphere(new Vector3(transform.position.x, maxY), 0.1f);
    }
}


