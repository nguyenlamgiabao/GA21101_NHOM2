using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SKillWarning : MonoBehaviour
{
    public float duration = 2f; // thời gian tồn tại
    private float timer;

    void OnEnable()
    {
        timer = duration;
    }

    void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            Destroy(gameObject);
        }
    }

    // gọi từ boss nếu muốn cập nhật vị trí theo target (vd player hoặc boss)
    public void FollowTarget(Transform target)
    {
        if (target != null)
            transform.position = target.position + new Vector3(0f, 1.5f, 0f);

    }
}
