using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Audio_Management : MonoBehaviour
{
    private AudioSource VFX_audio_Source;
    
    // Start is called before the first frame update
    void Start()
    {
        VFX_audio_Source = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void Play_VFX_Sound(AudioClip audioClip, float pitch)
    {
        VFX_audio_Source.pitch = pitch;
        VFX_audio_Source.PlayOneShot(audioClip);
    }
}
