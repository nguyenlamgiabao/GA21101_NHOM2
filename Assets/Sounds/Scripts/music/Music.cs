using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public class Music : MonoBehaviour
{
    [Header("0 = Phiêu lưu | 1 = Kịch tính")]
    public int musicType = 0; // 0 = phiêu lưu, 1 = kịch tính

    public AudioClip[] adventureClips; // nhạc phiêu lưu
    public AudioClip[] intenseClips;   // nhạc kịch tính

    public AudioMixerGroup sfxGroup;   // <-- Quan trọng
    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        // Gán vào AudioMixer group SFX
        if (sfxGroup != null)
            audioSource.outputAudioMixerGroup = sfxGroup;

        PlayRandomMusic();
    }

    void Update()
    {
        // Khi nhạc hiện tại phát xong thì phát bài mới
        if (!audioSource.isPlaying)
        {
            PlayRandomMusic();
        }
    }

    void PlayRandomMusic()
    {
        AudioClip[] selectedArray = null;

        // chọn mảng nhạc theo loại
        if (musicType == 0)
            selectedArray = adventureClips;
        else if (musicType == 1)
            selectedArray = intenseClips;

        if (selectedArray == null || selectedArray.Length == 0)
        {
            Debug.LogWarning("Chưa gán clip nào cho loại nhạc này!");
            return;
        }

        // random clip
        int randomIndex = Random.Range(0, selectedArray.Length);
        AudioClip randomClip = selectedArray[randomIndex];

        // phát nhạc
        audioSource.clip = randomClip;
        audioSource.Play();

        Debug.Log("Đang phát: " + randomClip.name);
    }
}
