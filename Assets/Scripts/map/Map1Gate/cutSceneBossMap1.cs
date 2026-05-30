using System.Collections;
using System.Collections.Generic;
using Cinemachine;
using UnityEngine;
using UnityEngine.SceneManagement;

public class cutSceneBossMap1 : MonoBehaviour
{
    public GameObject gate;
    public GameObject boss;
    public AudioSource collapseSFX;
    public AudioSource bossRoarSFX;

    public string nextSceneName;

    public float shakeDuration = 0.6f;
    public float shakeMagnitude = 0.3f;

    public CinemachineVirtualCamera vcam;
    public float zoomInSize = 3f;
    public float zoomSpeed = 1.5f;

    private bool triggered = false;
    private float originalCamSize;
    public float oldCamSize;
    private Transform midpoint; // điểm giữa player & boss

    public GameObject UI;

    // tránh camera bị lỗi không rung được 
    void Start()
    {
        vcam.m_Lens.OrthographicSize = oldCamSize;
        originalCamSize = vcam.m_Lens.OrthographicSize;
        // Tạo midpoint để camera follow
        GameObject midObj = new GameObject("CamMidPoint"); // để khỏi tạo obj ở ngoài thôi 
        midpoint = midObj.transform;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!triggered && collision.CompareTag("Player"))
        {
            triggered = true;

            collision.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
            collision.GetComponent<Animator>().SetBool("isRun", false);

            StartCoroutine(Cutscene(collision.gameObject));
        }
    }

    IEnumerator Cutscene(GameObject player)
    {
        // Khoá điều khiển player
        var movement = player.GetComponent<Player>();
        movement.enabled = false;
        player.GetComponent<Animator>().Play("player_idle");
        UI.SetActive(false);

        // Set midpoint ngay trước zoom
        //Vector3 midPos = (player.transform.position + boss.transform.position) / 2f;
        //midpoint.position = midPos;
        Vector3 midPos = boss.transform.position;
        midpoint.position = midPos;
        vcam.Follow = midpoint;

        // Zoom camera
        StartCoroutine(CameraZoomIn(player));

        // Âm sụp đổ
        collapseSFX.Play();
        yield return new WaitForSeconds(1f);

        // Hiện cổng
        gate.SetActive(true);
        yield return new WaitForSeconds(0.7f);

        // Boss xuất hiện
        boss.SetActive(true);
        bossRoarSFX.Play();
        yield return new WaitForSeconds(1.2f);

        // Ẩn cổng
        gate.SetActive(false);
        yield return new WaitForSeconds(0.4f);

        yield return new WaitForSeconds(0.4f);

        midPos = player.transform.position;
        midpoint.position = midPos;
        yield return new WaitForSeconds(0.4f);

        CoinUIManager.instance.OnLevelComplete();
        FindObjectOfType<PlayerHealth>().OnLevelComplete();
        SceneManager.LoadScene(nextSceneName);
    }

    IEnumerator CameraZoomIn(GameObject player)
    {
        while (vcam.m_Lens.OrthographicSize > zoomInSize)
        {
            // Update điểm giữa liên tục
            //Vector3 midPos = (player.transform.position + boss.transform.position) / 2f;
            //midpoint.position = midPos;

            Vector3 midPos = boss.transform.position;
            midpoint.position = midPos;

            // Zoom
            vcam.m_Lens.OrthographicSize -= Time.deltaTime * zoomSpeed;

            yield return null;
        }
    }
}
