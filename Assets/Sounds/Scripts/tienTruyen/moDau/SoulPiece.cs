using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoulPiece : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float disappearDelay = 0.5f;

    Transform target;
    Vector2 flyDir;
    bool isMoving = false;
    bool autoDisappear = false;

    void Update()
    {
        if (isMoving && target != null)
        {
            transform.position = Vector2.MoveTowards(
                transform.position,
                target.position,
                moveSpeed * Time.deltaTime
            );

            if (Vector2.Distance(transform.position, target.position) < 0.1f)
            {
                isMoving = false;
                if (autoDisappear)
                    Destroy(gameObject, disappearDelay);
            }
        }
        else if (isMoving && target == null)
        {
            // bay theo direction
            transform.Translate(flyDir * moveSpeed * Time.deltaTime);
        }
    }

    // Bay đến vị trí boss
    public void MoveTo(Transform t)
    {
        target = t;
        isMoving = true;
        autoDisappear = true;
    }

    // Bay thẳng lên trời
    public void FlyAwayUp()
    {
        flyDir = Vector2.up;
        target = null;
        isMoving = true;
        autoDisappear = true;
    }

    // Bay về player
    public void ReturnToPlayer(Transform player)
    {
        target = player;
        isMoving = true;
        autoDisappear = true;
    }

    // Bay ngẫu nhiên hướng khác (ví dụ Elenor soul)
    public void FlyAwayDifferentDirection()
    {
        float angle = Random.Range(30f, 150f);
        float rad = angle * Mathf.Deg2Rad;

        flyDir = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));
        target = null;
        isMoving = true;
        autoDisappear = true;
    }
}
