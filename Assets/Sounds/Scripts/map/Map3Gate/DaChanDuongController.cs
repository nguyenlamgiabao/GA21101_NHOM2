using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class DaChanDuongController : MonoBehaviour
{
    public BiaDa BiaDa;

    public TextMeshProUGUI textChanDuong;

    public bool isPlayerIn = false;

    public float TimeShowTextPerHit = 0f;

    public AudioClip[] BreakSOunds;

    private AudioSource audioSource;
    public float DaChangDuongHP = 30f;


    public GameObject DaChangDuongTile;


    public GameObject nextSceneObj;

    public float TimeShowBreakIt = 0f;

    private void Start()
    {
        BiaDa = FindAnyObjectByType<BiaDa>();
        audioSource = GetComponent<AudioSource>();
    }
    private void Update()
    {
        if ( TimeShowBreakIt> 0f)
        {
            TimeShowBreakIt -= Time.deltaTime;
        }
        if (BiaDa.AllowIndex == 2 && TimeShowBreakIt <= 0f)
        {
            textChanDuong.text = "";
        }
        if (BiaDa.AllowIndex < 2 && isPlayerIn)
        {
            isPlayerIn = false;
            textChanDuong.text = "Không thể phá hủy!";
            audioSource.PlayOneShot(BreakSOunds[0]);
        }

        if (BiaDa.AllowIndex == 2 && isPlayerIn)
        {
            isPlayerIn = false;
            audioSource.PlayOneShot(BreakSOunds[1]);
            DaChangDuongHP--;
        }
        if (TimeShowTextPerHit > 0f)
        {
            TimeShowTextPerHit -= Time.deltaTime;
        }
        else if(BiaDa.AllowIndex < 2 && TimeShowTextPerHit <= 0f)
        {
            textChanDuong.text = "";
        }
        if(DaChangDuongHP <= 0f)
        {
            gameObject.SetActive(false);
            DaChangDuongTile.SetActive(false);
            nextSceneObj.SetActive(true);
            FindAnyObjectByType<Audio_Management>().Play_VFX_Sound(BreakSOunds[2], 1f);
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("SwordBox"))
        {
            isPlayerIn = true;
            TimeShowTextPerHit = 1f;
        }
        if (collision.gameObject.CompareTag("Player") && BiaDa.AllowIndex == 2)
        {
            textChanDuong.text = "Hãy phá hủy nó!";
            TimeShowBreakIt = 1f;
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("SwordBox"))
        {
            isPlayerIn = false;
        }
    }
}
