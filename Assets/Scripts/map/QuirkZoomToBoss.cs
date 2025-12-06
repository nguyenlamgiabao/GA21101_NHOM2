using System.Collections;
using System.Collections.Generic;
using Cinemachine;
using UnityEngine;

public class QuirkZoomToBoss : MonoBehaviour
{
    public CinemachineVirtualCamera cam;

    public Transform player;
    public Transform boss;

    public MonoBehaviour scriptToTurnOff;

    public float zoomSize = 3f;        // size khi zoom
    public float zoomSpeed = 2f;       // tốc độ blend zoom
    public float bossLookTime = 2f;    // nhìn boss bao lâu

    private float originalSize;        // tự lấy size ban đầu

    private bool triggered = false;

    void Start()
    {
        // lấy size ban đầu của camera
        originalSize = cam.m_Lens.OrthographicSize;
        StartCutscene();
    }

    public void StartCutscene()
    {
        if (!triggered)
            StartCoroutine(Cutscene());
    }

    IEnumerator Cutscene()
    {
        triggered = true;

        // ========= 1. FOLLOW BOSS + ZOOM IN =========
        cam.Follow = boss;
        if (scriptToTurnOff != null)
        {
            scriptToTurnOff.enabled = false;
        }
        yield return StartCoroutine(ZoomTo(zoomSize));

        // Đứng nhìn boss tí
        yield return new WaitForSeconds(bossLookTime);

        // ========= 2. FOLLOW PLAYER + ZOOM OUT =========
        cam.Follow = player;
        if(scriptToTurnOff != null)
        {
            scriptToTurnOff.enabled = true;
        }
        yield return StartCoroutine(ZoomTo(originalSize));

        triggered = false;
    }

    IEnumerator ZoomTo(float targetSize)
    {
        float startSize = cam.m_Lens.OrthographicSize;
        float t = 0f;

        while (t < 1f)
        {
            t += Time.deltaTime * zoomSpeed;

            cam.m_Lens.OrthographicSize = Mathf.Lerp(startSize, targetSize, t);

            yield return null;
        }

    }
}
