using System.Collections;
using System.Collections.Generic;
using Cinemachine;
using UnityEngine;

public class SetCamSize : MonoBehaviour
{
    [Header("Camera Settings")]
    public float defaultOrthoSize = 1.5f;

    public PolygonCollider2D confinerShape; // optional
    public CinemachineVirtualCamera vCam;

    void Awake()
    {
        ResetCamera();
    }

    void ResetCamera()
    {
        if (vCam != null)
            vCam.m_Lens.OrthographicSize = defaultOrthoSize;

        var confiner = GetComponent<CinemachineConfiner2D>();
        if (confiner == null) return;

        // Nếu chưa được gán → tự tìm theo tag
        if (confinerShape == null)
        {
            GameObject boundObj = GameObject.FindGameObjectWithTag("Bound");
            if (boundObj != null)
                confinerShape = boundObj.GetComponent<PolygonCollider2D>();
        }

        // Gắn vào confiner
        if (confinerShape != null)
        {
            confiner.m_BoundingShape2D = confinerShape;
            confiner.InvalidateCache();
        }
        else
        {
            Debug.LogWarning("Không tìm thấy Bound có PolygonCollider2D!");
        }

    }
}
