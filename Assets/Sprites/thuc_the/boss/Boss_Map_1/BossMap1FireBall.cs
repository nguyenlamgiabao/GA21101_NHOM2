using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossMap1FireBall : MonoBehaviour
{
    public float lifeTime = 5f;
    public float damage = 100f;

    public AudioClip FireBallSound;
    private AudioSource FireBallSoundSource;
    private void Start()
    {
        FireBallSoundSource = GetComponent<AudioSource>();
        FireBallSoundSource.PlayOneShot(FireBallSound);
    }
    void Update()
    {
        lifeTime -= Time.deltaTime;
        if (lifeTime <= 0) Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            var player = collision.GetComponent<PlayerHealth>();
            if (player != null)
                player.PlayerTakeDamage(damage);

        }
        if (collision.gameObject.CompareTag("SwordBox"))
        {
            Destroy(gameObject);
        }
    }
}
