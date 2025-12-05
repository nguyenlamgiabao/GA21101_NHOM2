using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CloudMover : MonoBehaviour
{
    public float speed;
    public int dir;
    public float destroyPointX;

    void Update()
    {
        transform.Translate(Vector2.right * dir * speed * Time.deltaTime);

        if (dir == -1)
        {
            if (transform.position.x <= destroyPointX)
                Destroy(gameObject);
        }
        else if (dir == 1)
        {
            if (transform.position.x >= destroyPointX)
                Destroy(gameObject);
        }
    }
}
