using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayRandomSound : MonoBehaviour
{
    [Header("Audio")]
    //public AudioSource audioSource;
    public AudioClip[] horrorClips;

    [Header("Timing")]
    public float minDelay = 5f;
    public float maxDelay = 12f;

    [Header("Chance")]
    [Range(0f, 1f)]
    public float playChance = 0.4f; // 40% cơ hội phát

    void Start()
    {
        StartCoroutine(RandomSoundLoop());
    }

    IEnumerator RandomSoundLoop()
    {
        while (true)
        {
            float waitTime = Random.Range(minDelay, maxDelay);
            yield return new WaitForSeconds(waitTime);

            float roll = Random.value; // 0 -> 1

            if (roll <= playChance && horrorClips.Length > 0)
            {
                AudioClip clip = horrorClips[Random.Range(0, horrorClips.Length)];
                FindAnyObjectByType<Audio_Management>().Play_VFX_Sound(clip, 1f);
            }
        }
    }
}
