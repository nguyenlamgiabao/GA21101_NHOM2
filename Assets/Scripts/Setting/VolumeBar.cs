using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public class VolumeBar : MonoBehaviour
{
    public int currentValue = 10;
    public int maxValue = 10;

    public Transform container;
    public GameObject slotPrefab;

    public AudioMixer audioMixer;
    public string mixerParameter;    // ví dụ: "Âm thanh", "Nhạc", "Hiệu ứng"

    private List<GameObject> slots = new List<GameObject>();

    void Start()
    {
        RefreshSlots();
        UpdateMixer();
    }

    public void Increase()
    {
        if (currentValue < maxValue)
        {
            currentValue++;
            AddSlot();
            UpdateMixer();
        }
    }

    public void Decrease()
    {
        if (currentValue > 0)
        {
            currentValue--;
            RemoveSlot();
            UpdateMixer();
        }
    }

    private void AddSlot()
    {
        GameObject g = Instantiate(slotPrefab, container);
        slots.Add(g);
    }

    private void RemoveSlot()
    {
        GameObject g = slots[slots.Count - 1];
        Destroy(g);
        slots.RemoveAt(slots.Count - 1);
    }

    private void RefreshSlots()
    {
        foreach (var s in slots)
            Destroy(s);

        slots.Clear();

        for (int i = 0; i < currentValue; i++)
            AddSlot();
    }

    private void UpdateMixer()
    {
        float dB = ToDecibel((float)currentValue / maxValue);
        audioMixer.SetFloat(mixerParameter, dB);
    }

    private float ToDecibel(float value)
    {
        if (value <= 0f)
            return -80f;

        return Mathf.Log10(value) * 20f;
    }
}
