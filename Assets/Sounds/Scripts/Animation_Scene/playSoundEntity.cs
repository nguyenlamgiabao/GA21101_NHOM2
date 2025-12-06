using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class playSoundEntity : MonoBehaviour
{
    public AudioClip AttackSound;

    public void PlayAttackSound()
    {
        FindAnyObjectByType<Audio_Management>().Play_VFX_Sound(AttackSound, 1f);
    }
}
