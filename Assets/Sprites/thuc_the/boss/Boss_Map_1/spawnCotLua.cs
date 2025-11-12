using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class spawnCotLua : MonoBehaviour
{
    [Header("Prefab & Timing")]
    public GameObject prefabToSpawn;         // prefab cột lửa
    public float spawnInterval = 1.0f;       // khoảng thời gian giữa 2 spawn (giây). <=0 = spawn 1 lần ở Start
    public int burstCount = 1;               // số prefab spawn mỗi lần (1 = 1)
    public float initialDelay = 0f;          // delay trước lần spawn đầu
    public float prefabLifetime = 5f;        // >0 => Destroy sau thời gian này (giây). =0 => không tự hủy

    [Header("Area (center relative to this transform)")]
    public Vector2 areaCenter = Vector2.zero; // tâm vùng, relative tới transform.position
    public Vector2 areaSize = new Vector2(4f, 2f); // kích thước vùng (width, height)

    [Header("Spawn options")]
    public bool alignToGroundY = false;      // nếu true, cố định y = bottom của vùng (dùng cho platform)
    public Transform parentForSpawned;       // optional parent cho các instance

    [Header("Debug")]
    public bool drawGizmo = true;
    public Color gizmoColor = new Color(1f, 0.3f, 0.1f, 0.25f);

    void Start()
    {
        if (prefabToSpawn == null)
        {
            Debug.LogWarning("[SpawnPrefabInArea] prefabToSpawn chưa gán!");
            return;
        }

        if (spawnInterval > 0f)
        {
            StartCoroutine(SpawnLoop());
        }
        else
        {
            // spawn 1 lần duy nhất ở Start (after initialDelay)
            if (initialDelay > 0f) StartCoroutine(SpawnOnceAfterDelay(initialDelay));
            else SpawnBurst();
        }
    }

    IEnumerator SpawnOnceAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        SpawnBurst();
    }

    IEnumerator SpawnLoop()
    {
        if (initialDelay > 0f) yield return new WaitForSeconds(initialDelay);

        while (true)
        {
            SpawnBurst();
            yield return new WaitForSeconds(spawnInterval);
        }
    }

    void SpawnBurst()
    {
        for (int i = 0; i < burstCount; i++)
        {
            Vector3 spawnPos = GetRandomPositionInArea();
            GameObject go = Instantiate(prefabToSpawn, spawnPos, Quaternion.identity, parentForSpawned);
            // nếu muốn quay theo hướng random: go.transform.rotation = Quaternion.Euler(0,0,Random.Range(0f,360f));
            if (prefabLifetime > 0f)
            {
                Destroy(go, prefabLifetime);
            }
        }
    }

    Vector3 GetRandomPositionInArea()
    {
        // area relative to this.transform.position
        Vector3 worldCenter = transform.position + (Vector3)areaCenter;

        float halfW = areaSize.x * 0.5f;
        float halfH = areaSize.y * 0.5f;

        float x = Random.Range(worldCenter.x - halfW, worldCenter.x + halfW);
        float y;

        if (alignToGroundY)
        {
            // bottom edge: worldCenter.y - halfH
            y = worldCenter.y - halfH;
        }
        else
        {
            y = Random.Range(worldCenter.y - halfH, worldCenter.y + halfH);
        }

        return new Vector3(x, y, 0f);
    }

    void OnDrawGizmosSelected()
    {
        if (!drawGizmo) return;
        Gizmos.color = gizmoColor;
        Vector3 center = transform.position + (Vector3)areaCenter;
        Vector3 size = new Vector3(areaSize.x, areaSize.y, 0.01f);
        Gizmos.DrawCube(center, size);

        // border
        Gizmos.color = new Color(gizmoColor.r, gizmoColor.g, gizmoColor.b, 1f);
        Gizmos.DrawWireCube(center, size);
    }
}
