using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HItAndDrop : MonoBehaviour
{
    public GameObject dropPrefab;
    public float dropForce = 2f;
    bool dropped = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!dropped && collision.CompareTag("SwordBox"))
        {
            dropped = true;
            Drop();
        }
    }

    void Drop()
    {
        // tạo item rơi
        GameObject drop = Instantiate(dropPrefab, transform.position, Quaternion.identity);

        // văng nhẹ trái/phải
        Rigidbody2D rb = drop.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            float dir = Random.value > 0.5f ? 1 : -1;
            rb.AddForce(new Vector2(dir * dropForce, dropForce * 3), ForceMode2D.Impulse);
        }

        // tắt object gốc
        gameObject.SetActive(false);
    }
}
