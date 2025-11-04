using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Audio_Management : MonoBehaviour
{
    private AudioSource audioSource;
    
    // Start is called before the first frame update
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void Play_VFX_Sound(AudioClip audioClip)
    {
        audioSource.PlayOneShot(audioClip);
    }
}
