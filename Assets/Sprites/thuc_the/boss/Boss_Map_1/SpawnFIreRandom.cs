using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnFIreRandom : MonoBehaviour
{
    [Header("Danh sách prefab có thể triệu hồi")]
    public GameObject[] prefabs;

    [Header("Kích thước vùng spawn (theo đơn vị Unity)")]
    public Vector2 spawnAreaSize = new Vector2(10f, 5f);

    [Header("Số lượng object muốn spawn")]
    public int spawnCount = 5;

    [Header("Khoảng thời gian giữa các lần spawn (0 = spawn ngay lập tức)")]
    public float spawnInterval = 0f;

    private float timer;

    void Start()
    {
        timer = spawnInterval;
        if (spawnInterval == 0)
        {
            SpawnAll();
        }
    }

    void Update()
    {
        if (spawnInterval > 0)
        {
            timer -= Time.deltaTime;
            if (timer <= 0f)
            {
                SpawnOne();
                timer = spawnInterval;
            }
        }
    }

    void SpawnAll()
    {
        for (int i = 0; i < spawnCount; i++)
            SpawnOne();
    }

    void SpawnOne()
    {
        if (prefabs.Length == 0) return;

        // Chọn ngẫu nhiên prefab
        GameObject prefab = prefabs[Random.Range(0, prefabs.Length)];

        // Tạo vị trí ngẫu nhiên trong vùng
        Vector2 randomPos = new Vector2(
            Random.Range(-spawnAreaSize.x / 2, spawnAreaSize.x / 2),
            Random.Range(-spawnAreaSize.y / 2, spawnAreaSize.y / 2)
        );

        // Cộng thêm vị trí của object spawner (để vùng nằm quanh spawner)
        Vector2 spawnPos = (Vector2)transform.position + randomPos;

        // Triệu hồi
        Instantiate(prefab, spawnPos, Quaternion.identity);
    }

    // Vẽ vùng spawn trong Scene để dễ chỉnh
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(transform.position, spawnAreaSize);
    }
}
