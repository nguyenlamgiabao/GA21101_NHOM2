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


    private void Start()
    {
        BiaDa = FindAnyObjectByType<BiaDa>();
        audioSource = GetComponent<AudioSource>();
    }
    private void Update()
    {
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
        else
        {
            textChanDuong.text = "";
        }
        if(DaChangDuongHP <= 0f)
        {
            gameObject.SetActive(false);
            DaChangDuongTile.SetActive(false);
            audioSource.PlayOneShot(BreakSOunds[2]);
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("SwordBox"))
        {
            isPlayerIn = true;
            TimeShowTextPerHit = 1f;
            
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
