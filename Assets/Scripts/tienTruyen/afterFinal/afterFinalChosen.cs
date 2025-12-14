using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class afterFinalChosen : MonoBehaviour
{
    [Header("Grave Type")]
    [Tooltip("0 = Normal Grave | 1 = Final Grave")]
    public int graveType;

    [Header("UI Buttons")]
    public GameObject placeFlowerButton;
    public GameObject forgiveButton;
    public GameObject leaveButton;

    [Header("Spawn Object")]
    public GameObject objectToSpawn;
    public Transform spawnPoint;

    private bool hasInteracted = false;

    // Đếm số mộ đã đặt hoa
    public static int gravesCompleted = 0;

    private void Start()
    {
        HideAllButtons();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.gameObject.CompareTag("Player") || hasInteracted) return;

        // Mộ thường
        if (graveType == 0)
        {
            placeFlowerButton.SetActive(true);
        }
        // Mộ cuối
        else if (graveType == 1)
        {
            if (gravesCompleted >= 2)
            {
                forgiveButton.SetActive(true);
                leaveButton.SetActive(true);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        HideAllButtons();
    }

    void HideAllButtons()
    {
        if (placeFlowerButton) placeFlowerButton.SetActive(false);
        if (forgiveButton) forgiveButton.SetActive(false);
        if (leaveButton) leaveButton.SetActive(false);
    }

    // ===== BUTTON EVENTS =====

    public void PlaceFlower()
    {
        if (hasInteracted) return;

        SpawnObject();
        gravesCompleted++;
        hasInteracted = true;
        HideAllButtons();
    }

    public void Forgive()
    {
        if (hasInteracted) return;

        SpawnObject();
        hasInteracted = true;
        HideAllButtons();

        Debug.Log("Forgiveness chosen.");
    }

    public void Leave()
    {
        HideAllButtons();
        Debug.Log("Player left.");
    }

    void SpawnObject()
    {
        if (objectToSpawn && spawnPoint)
        {
            Instantiate(objectToSpawn, spawnPoint.position, Quaternion.identity);
        }
    }
}
