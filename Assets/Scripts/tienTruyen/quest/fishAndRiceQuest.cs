using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class fishAndRiceQuest : MonoBehaviour
{
    [Header("UI Elements")]
    public GameObject questPanel;    // Panel nhỏ trên UI
    public TextMeshProUGUI questText;           // Text hiển thị lời thoại
    public TextMeshProUGUI progressText;        // Text hiển thị số lượng hiện tại
    public TextMeshProUGUI progressText2;

    [Header("Quest Settings")]
    public int totalFish = 3;
    public int totalRice = 5;

    int collectedFish = 0;
    int collectedRice = 0;

    bool questStarted = false;

    void Start()
    {
        questPanel.SetActive(false); // ẩn lúc đầu
        UpdateProgressText();
    }

    public void StartQuest()
    {
        if (questStarted) return;

        questStarted = true;
        questPanel.SetActive(true);
        questText.text = "Hãy bắt cá và gặt lúa!";
        UpdateProgressText();
    }

    public void CollectFish()
    {
        if (!questStarted) return;

        collectedFish++;
        UpdateProgressText();
        CheckQuestComplete();
    }

    public void CollectRice()
    {
        if (!questStarted) return;

        collectedRice++;
        UpdateProgressText();
        CheckQuestComplete();
    }

    void UpdateProgressText()
    {
        progressText.text = $"Cá: {collectedFish}/{totalFish}";
        progressText2.text = $"Lúa: {collectedRice}/{totalRice}";
    }

    void CheckQuestComplete()
    {
        if (collectedFish >= totalFish && collectedRice >= totalRice)
        {
            questText.text = "Nhiệm vụ hoàn thành!";
        }
    }
}
