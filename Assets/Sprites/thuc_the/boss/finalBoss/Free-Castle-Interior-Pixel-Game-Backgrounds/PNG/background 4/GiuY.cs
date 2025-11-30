using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GiuY : MonoBehaviour
{
    public float y;

    private void Update()
    {
        transform.position = new Vector3(transform.position.x, y, transform.position.z);
    }
}
