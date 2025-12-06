using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlaySound : MonoBehaviour
{
    public AudioClip Player_Landing_Sound;
    public AudioClip Player_Jumping_Sound;
    public AudioClip Player_FootStep_Sound;
    [SerializeField] private AudioClip[] AttackComboSounds;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void Play_Jump_Sound()
    {
        FindObjectOfType<Audio_Management>().Play_VFX_Sound(Player_Jumping_Sound, 1);
    }
    public void Play_Landing_Sound()
    {
        FindObjectOfType<Audio_Management>().Play_VFX_Sound(Player_Landing_Sound, 1);
    }
    public void Play_PlayerFootStep_Sound()
    {
        if (GetComponent<PlayerJump>().GetGroundStatus())
        {
            FindObjectOfType<Audio_Management>().Play_VFX_Sound(Player_FootStep_Sound, 1f);
        }
    }
    public void PlayerAttackComboSound()
    {
        int count = FindObjectOfType<PlayerAttack>().GetAttackCount();
        int index = count - 1;

        if (index >= 0 && index < AttackComboSounds.Length)
        {
            FindObjectOfType<Audio_Management>().Play_VFX_Sound(AttackComboSounds[index], 1f);
        }
        else
        {
            Debug.LogWarning("ComboSound: index out of range = " + index);
        }
    }

    public void PlayerCrouchAttackSound()
    {
        FindObjectOfType<Audio_Management>().Play_VFX_Sound(AttackComboSounds[3], 1f);
    }
    public void PlayerLightCrouchAttackSound()
    {
        FindObjectOfType<Audio_Management>().Play_VFX_Sound (AttackComboSounds[2], 1f);
    }
}
