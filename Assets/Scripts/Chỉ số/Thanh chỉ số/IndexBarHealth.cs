using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IndexBarHealth : MonoBehaviour
{
    public int currentValue = 0;
    public int maxValue = 10;

    public Transform container;
    public GameObject slotPrefab;
    List<GameObject> slots = new List<GameObject>();

    void Start()
    {
        currentValue = PlayerStatsData.instance.indexHealth;
        Refresh();
    }

    public void Increase()
    {
        if (currentValue >= maxValue) return;

        currentValue++;
        PlayerStatsData.instance.indexHealth = currentValue;
        PlayerStatsData.instance.Save();
        Refresh();
    }

    public void Refresh()
    {
        foreach (var s in slots) Destroy(s);
        slots.Clear();

        for (int i = 0; i < currentValue; i++)
            slots.Add(Instantiate(slotPrefab, container));
    }
}