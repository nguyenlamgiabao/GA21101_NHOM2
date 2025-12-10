using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class IndexBar : MonoBehaviour
{
    public int currentValue = 0;
    public int maxValue = 10;
    public Image[] bars;

    public Transform container;
    public GameObject slotPrefab;

    private List<GameObject> slots = new List<GameObject>();

    void Start()
    {
        RefreshSlots();
    }

    void OnEnable()
    {
        RefreshSlots();
    }

    public void Increase()
    {
        if (currentValue < maxValue)
        {
            currentValue++;
            AddSlot();
        }
    }


    public void LoadIndex(int savedValue)
    {
        currentValue = savedValue;
        UpdateBarUI();
    }

    public void UpdateBarUI()
    {
        for (int i = 0; i < bars.Length; i++)
        {
            bars[i].enabled = i < currentValue;
        }
    }


    private void AddSlot()
    {
        GameObject g = Instantiate(slotPrefab, container);
        slots.Add(g);
    }

    private void RefreshSlots()
    {
        // Xóa tất cả các slot hiện có
        foreach (GameObject g in slots)
        {
            Destroy(g);
        }
        slots.Clear();

        // Tạo lại các slot dựa trên currentValue
        for (int i = 0; i < currentValue; i++)
        {
            GameObject g = Instantiate(slotPrefab, container);
            slots.Add(g);
        }
    }
}
