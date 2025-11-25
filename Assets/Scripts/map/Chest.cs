using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Chest : MonoBehaviour
{
    [Header("Settings")]
    public KeyCode openKey = KeyCode.O; // phím mở rương
    public Vector3 spawnOffset = new Vector3(0, 0.5f, 0);

    private Animator anim;
    private bool playerInRange = false;
    private bool opened = false;

    public int minAward;
    public int maxAward;

    public GameObject OpenText;

    void Start()
    {
        anim = GetComponent<Animator>();
        anim.Play("ChestIdle"); // animation idle ban đầu
        if (OpenText != null)
        {
            OpenText.SetActive(false);
        }
    }

    void Update()
    {
        if (playerInRange && !opened && Input.GetKeyDown(openKey))
        {
            OpenChest();
        }
    }

    void OpenChest()
    {
        opened = true;
        anim.Play("ChestOpen");    // chạy animation mở 1 lần
        SpawnMoney();              // gọi hàm spawn tiền


        Destroy(gameObject, 0.8f);
    }

    void SpawnMoney()
    {
        int randomCoins = Random.Range(minAward, maxAward);
        FindObjectOfType<SpawnCoin>().SpawnCoins(transform.position, randomCoins);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerInRange = true;
            if (OpenText != null)
            {
                OpenText.SetActive(true);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerInRange = false;
            if (OpenText != null)
            {
                OpenText.SetActive(false);
            }
        }
    }
}
