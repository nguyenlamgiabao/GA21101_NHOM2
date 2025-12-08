using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class camerasize : MonoBehaviour
{
    public Camera mainCam;

    [Header("Sizes")]
    public float normalSize = 5f;
    public float zoomedSize = 3.5f;

    [Header("Speed")]
    public float zoomSpeed = 3f;

    private float targetSize;

    void Start()
    {
        if (mainCam == null) mainCam = Camera.main;
        targetSize = normalSize;
    }

    void Update()
    {
        // Thu phóng bằng deltaTime
        if (Mathf.Abs(mainCam.orthographicSize - targetSize) > 0.01f)
        {
            mainCam.orthographicSize = Mathf.Lerp(
                mainCam.orthographicSize,
                targetSize,
                Time.deltaTime * zoomSpeed
            );
        }
    }

    // Gọi để thu nhỏ camera
    public void ZoomIn()
    {
        targetSize = zoomedSize;
    }

    // Gọi để trả camera về như cũ
    public void ZoomOut()
    {
        targetSize = normalSize;
    }
}
