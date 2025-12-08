using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCheckPoint : MonoBehaviour
{
    public Transform checkpoint;  // Gán trong Inspector

    public void TeleportToCheckpoint()
    {
        transform.position = checkpoint.position;
    }  
}
