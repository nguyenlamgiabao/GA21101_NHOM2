using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class finalBossPhase2 : MonoBehaviour
{
    [Header("Points")]
    public Transform topPoint;
    public Transform bottomPoint;
    public float pointA = -3f;
    public float pointB = 3f;

    [Header("Prefabs")]
    public GameObject[] warningPrefabs;   // cảnh báo chiêu 1
    public GameObject[] attackPrefabs;    // chiêu 1
    public GameObject[] bulletPrefabs;       // chiêu bắn đạn
    public GameObject bulletWarningPrefab;// cảnh báo chiêu bắn đạn

    [Header("Settings")]
    public float minDelay = 1f;
    public float maxDelay = 3f;
    public float flySpeed = 3f;
    public float prepareTime = 1f;
    public float afterAttackDelay = 1f;

    [Header("Chiêu 1 (AOE Nhiều Hit)")]
    public int attackCount = 3;
    public float warningLeadTime = 0.5f;   // >>> cảnh báo đi trước chiêu thật

    [Header("Chiêu 2 (Bắn Đạn)")]
    public int bulletCount = 10;
    public float bulletSpeed = 7f;

    private bool isAttacking = false;

    public camerasize camerasize;
    private void Start()
    {
        camerasize =  FindAnyObjectByType<camerasize>();
        StartCoroutine(AttackLoop());
    }

    IEnumerator AttackLoop()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(minDelay, maxDelay));
            StartCoroutine(DoAttack());
        }
    }

    IEnumerator DoAttack()
    {
        if (isAttacking) yield break;
        isAttacking = true;

        // Boss bay lên chuẩn bị
        camerasize.ZoomOut();
        yield return StartCoroutine(FlyTo(topPoint.position));
        yield return new WaitForSeconds(prepareTime);

        // ===============================
        //           CHIÊU 1: VÙNG RƠI
        // ===============================
        for (int i = 0; i < attackCount; i++)
        {
            float randX = Random.Range(pointA, pointB);

            // vị trí cảnh báo & tấn công
            Vector2 warnPos = new Vector2(randX, bottomPoint.position.y);
            Vector2 attackPos = new Vector2(randX, bottomPoint.position.y);

            // cảnh báo

            int randomNumber = Random.Range(0, warningPrefabs.Length);
            GameObject warn = warningPrefabs[randomNumber];
            Instantiate(warn, warnPos, Quaternion.identity);

            // đợi cảnh báo lead time
            yield return new WaitForSeconds(warningLeadTime);

            // chiêu thật 
            GameObject atk = attackPrefabs[randomNumber];
            Instantiate(atk, attackPos, Quaternion.identity);

            yield return new WaitForSeconds(0.1f);
        }

        // ===============================
        //       CHIÊU 2: BẮN ĐẠN
        // ===============================
        // 1 cảnh báo duy nhất
        if (bulletWarningPrefab)
            Instantiate(bulletWarningPrefab, bottomPoint.position, Quaternion.identity);

        // đợi cảnh báo
        yield return new WaitForSeconds(warningLeadTime);

        for (int i = 0; i < attackCount; i++)
        {
            // bắn bulletCount viên đạn xuống random A–B
            ShootBulletsRandom();
            yield return new WaitForSeconds(1.5f);
        }
        // ===============================

        yield return new WaitForSeconds(afterAttackDelay);

        // boss bay xuống
        camerasize.ZoomIn();
        yield return StartCoroutine(FlyTo(bottomPoint.position));
        isAttacking = false;
    }

    // --------------------------------------
    //   BẮN ĐẠN random vị trí giữa A–B
    // --------------------------------------
    void ShootBulletsRandom()
    {
        if (bulletPrefabs == null || bulletPrefabs.Length == 0) return;

        // Random 1 loại đạn duy nhất cho cả đợt bắn
        GameObject bullet = bulletPrefabs[Random.Range(0, bulletPrefabs.Length)];

        Vector2 shootOrigin = topPoint.position;

        for (int i = 0; i < bulletCount; i++)
        {
            float randX = Random.Range(pointA, pointB);
            Vector2 targetPos = new Vector2(randX, bottomPoint.position.y);

            // Hướng bắn
            Vector2 dir = (targetPos - shootOrigin).normalized;

            // Spawn đạn
            GameObject b = Instantiate(bullet, shootOrigin, Quaternion.identity);

            // Xoay đạn theo hướng
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            b.transform.rotation = Quaternion.Euler(0, 0, angle);

            // Cho đạn bay
            Rigidbody2D rb = b.GetComponent<Rigidbody2D>();
            if (rb != null)
                rb.linearVelocity = dir * bulletSpeed;
        }
    }

    IEnumerator FlyTo(Vector2 t)
    {
        while (Vector2.Distance(transform.position, t) > 0.1f)
        {
            transform.position = Vector2.MoveTowards(
                transform.position,
                t,
                flySpeed * Time.deltaTime
            );
            yield return null;
        }

    }
}
