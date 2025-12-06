using System.Collections;
using System.Collections.Generic;
using Cinemachine;
using TMPro;
using UnityEngine;

public class BiaDa : MonoBehaviour
{
    public TextMeshProUGUI BiaDaText;
    public int AllowIndex = 0;

    public string[] biaDaTextIndex_1;
    public int indexText = 0;

    public bool isPlayerIn = false;

    public GameObject TryToKillPlayerObject;

    public float showTextTime = -1f;


    public CinemachineVirtualCamera cam;
    private float defaultCamSize;
    private Transform defaultTarget;
    public float zoomSize = 3f;
    public float zoomDuration = 1.2f;
    private bool hasZoomed = false;

    public GameObject ChuSauGiaiPhongAn;


    public GameObject backGround; //tắt cái này khi đang zoom
    private void Start()
    {
        biaDaTextIndex_1 = new string[]
        {
            "Ấn E để nạp năng lượng!",
            "Lối đi đã được mở!",
            "Hãy mau chạy vào lối ra!!!"
        };
    }
    private void Update()
    {
        if (AllowIndex == 2)
        {
           
            if (showTextTime > 0f)
            {
                showTextTime -= Time.deltaTime;
                BiaDaText.text = biaDaTextIndex_1[indexText];
                ChuSauGiaiPhongAn.SetActive(true);
            }
            if (showTextTime <= 0f && indexText < biaDaTextIndex_1.Length -1)
            {
                indexText++;
                BiaDaText.text = biaDaTextIndex_1[indexText];
            }


            if (indexText == biaDaTextIndex_1.Length - 1)
            {
                TryToKillPlayerObject.SetActive(true);

                if (!hasZoomed)
                {
                    StartCoroutine(ZoomOneCam());
                    hasZoomed = true;
                }
            }
        }
        if (indexText == biaDaTextIndex_1.Length - 1)
        {
            TryToKillPlayerObject.SetActive(true);
        }
        if (!isPlayerIn) { BiaDaText.text = ""; return; }
        if (AllowIndex == 0)
        {
            BiaDaText.text = "Cần nạp năng lượng!";
        }
        if (AllowIndex == 1)
        {
            BiaDaText.text = biaDaTextIndex_1[indexText];
            if (Input.GetKeyDown(KeyCode.E))
            {
                if (indexText < biaDaTextIndex_1.Length - 2)
                {
                    indexText++;
                }
                if (indexText == biaDaTextIndex_1.Length - 2)
                {
                    AllowIndex = 2;
                    showTextTime = 1f;
                }
            }

        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            isPlayerIn = true;
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            isPlayerIn = false;
        }
    }
    private IEnumerator ZoomOneCam()
    {
        // Lưu lại target + size trước đó
        defaultTarget = cam.Follow;
        defaultCamSize = cam.m_Lens.OrthographicSize;

        // Chuyển camera sang quái
        cam.Follow = TryToKillPlayerObject.transform;

        // tắt background

        backGround.SetActive(false);

        // Bắt đầu zoom
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / 0.4f; // 0.4s zoom in
            cam.m_Lens.OrthographicSize = Mathf.Lerp(defaultCamSize, zoomSize, t);
            yield return null;
        }

        // Giữ focus
        yield return new WaitForSeconds(zoomDuration);

        // Zoom-out + trả follow về player
        t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / 0.4f;
            cam.m_Lens.OrthographicSize = Mathf.Lerp(zoomSize, defaultCamSize, t);
            yield return null;
        }


        //bật lại background
        backGround.SetActive(true);
        
        cam.Follow = defaultTarget;
    }
    }