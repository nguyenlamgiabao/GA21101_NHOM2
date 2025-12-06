using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TutorialZone : MonoBehaviour
{
    public int stepIndex; // bước tutorial mà zone này unlock

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            TutorialManager.instance.TriggerNextStep(stepIndex);
        }
    }
}

