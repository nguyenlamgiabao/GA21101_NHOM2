using System.Collections;
using System.Collections.Generic;
using Cinemachine;
using UnityEngine;

public class SetCamSize : MonoBehaviour
{
    [Header("Camera Settings")]
    public float defaultOrthoSize = 1.5f;   // chỉnh theo ý bạn

    public CinemachineVirtualCamera vCam;

    void Awake()
    {
        //vCam = GetComponent<CinemachineVirtualCamera>();
        ResetCamera();
    }

    void ResetCamera()
    {
        if (vCam != null)
        {
            vCam.m_Lens.OrthographicSize = defaultOrthoSize;

            // Nếu có Confiner → Reset cache luôn
            var confiner = GetComponent<CinemachineConfiner2D>();
            if (confiner)
                confiner.InvalidateCache();
        }
    }
}
