using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Parallax : MonoBehaviour
{
    public float startPosition, Length, parallaxEffect;
    public GameObject Camera;
    // Start is called before the first frame update
    void Start()
    {
        startPosition = transform.position.x;
        Length = GetComponent<SpriteRenderer>().bounds.size.x;
    }

    // Update is called once per frame
    void Update()
    {
        float temp = (Camera.transform.position.x * (1 - parallaxEffect));
        float dist = (Camera.transform.position.x * parallaxEffect);
        transform.position = new Vector3(startPosition + dist, transform.position.y, transform.position.z);
        if (temp > startPosition + Length) startPosition += Length;
        else if (temp < startPosition - Length) startPosition -= Length;
    }
}
