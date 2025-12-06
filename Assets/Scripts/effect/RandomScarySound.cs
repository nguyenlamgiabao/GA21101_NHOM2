using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RandomScarySound : MonoBehaviour
{
    [Header("Audio Settings")]
    public AudioSource audioSource;
    public AudioClip[] sounds;

    [Range(0f, 1f)]
    public float chanceToPlay = 0.05f; // 5% ra tiếng

    public float interval = 5f; // mỗi 5 giây kiểm tra 1 lần
    private float timer;

    void Start()
    {
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= interval)
        {
            timer = 0f;

            float r = Random.value;
            if (r < chanceToPlay)
            {
                PlayRandomSound();
            }
        }
    }

    void PlayRandomSound()
    {
        if (sounds.Length == 0) return;

        int index = Random.Range(0, sounds.Length);
        audioSource.PlayOneShot(sounds[index]);
    }
}
