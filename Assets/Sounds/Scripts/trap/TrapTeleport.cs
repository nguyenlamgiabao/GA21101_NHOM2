using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class trap_chet_ngay : MonoBehaviour
{

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {

            if (collision.gameObject.GetComponent<PlayerCheckPoint>() != null)
            {
                collision.gameObject.GetComponent<PlayerCheckPoint>().TeleportToCheckpoint();
            }
        }
    }
}
