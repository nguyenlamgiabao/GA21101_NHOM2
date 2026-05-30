using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FrostSkill : MonoBehaviour
{
    public float Damage;
    public float LifeTime;

    public bool skillTouchPlayer;
    private Rigidbody2D playerRB;
    private void Start()
    {
        Destroy(gameObject, LifeTime);
        playerRB = FindObjectOfType<Player>().GetComponent<Rigidbody2D>();
    }
    private void Update()
    {
        setSpeedToZero();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.GetComponent<PlayerHealth>().PlayerTakeDamage(Damage);
            skillTouchPlayer = true;
        }
    }

    void setSpeedToZero()
    {
        if (skillTouchPlayer && playerRB != null)
        {
            playerRB.linearVelocity = Vector2.zero;
        }
    }
}
