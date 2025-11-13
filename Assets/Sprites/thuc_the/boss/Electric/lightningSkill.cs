using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class lightningSkill : MonoBehaviour
{
    public float LifeTime;
    private void Start()
    {
        Destroy(gameObject, LifeTime);
    }

    //private void OnTriggerEnter2D(Collider2D collision)
    //{
    //    if (collision.gameObject.CompareTag("Player"))
    //    {

    //    }
    //}
}
