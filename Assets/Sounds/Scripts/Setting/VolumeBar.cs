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

    void OnEnable()
    {
        float savedValue = 1f;

        if (mixerParameter == "Âm thanh") savedValue = AudioManager.Instance.masterValue;
        if (mixerParameter == "Nhạc") savedValue = AudioManager.Instance.musicValue;
        if (mixerParameter == "Hiệu ứng") savedValue = AudioManager.Instance.sfxValue;

        currentValue = Mathf.RoundToInt(savedValue * maxValue);

        RefreshSlots();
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
        float value = (float)currentValue / maxValue;
        AudioManager.Instance.SetVolume(mixerParameter, value);
    }

    private float ToDecibel(float value)
    {
        if (value <= 0f)
            return -80f;

        return Mathf.Log10(value) * 20f;
    }
}
