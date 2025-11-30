using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ConTrauHealth : MonoBehaviour
{
    [Header("Health Settings")]
    public float Health;
    public float MaxHealth;
    public float DamageTaken;

    [Header("Spawn Settings")]
    public GameObject ObjectToSpawn; // Object bật ra khi chết
    public int isBig = 0;            // 0 = bình thường, 1 = có hiệu ứng phóng to + chớp

    [Header("Effect Settings")]
    public float scaleUpAmount = 1.2f;      // Tỉ lệ phóng to
    public float effectDuration = 0.3f;     // Thời gian hiệu ứng
    public SpriteRenderer spriteRenderer;   // Sprite của con trâu (để chớp trắng đen)

    public float SpawnHeight;

    private Vector3 originalScale;

    public AudioClip MooingSound;

    public bool isDead = false;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        Health = MaxHealth;
        originalScale = transform.localScale;

        var bar = GetComponent<TrauHealthBar>();
        bar.SetHealth(Health);
        bar.SetMaxHealth(MaxHealth);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("SwordBox"))
        {
            DamageTaken = FindObjectOfType<PlayerAttack>().GetDamage();
            TakeDamage();
        }
        else if (collision.gameObject.CompareTag("fireball"))
        {
            DamageTaken = FindObjectOfType<fireBall>().GetDamage();
            TakeDamage();
        }
    }

    void TakeDamage()
    {
        Health -= DamageTaken;
        var bar = GetComponent<TrauHealthBar>();
        bar.SetHealth(Health);
        bar.SetFillAmount();

        if (Health <= 0f)
        {
            if (isBig == 1)
                StartCoroutine(BigDeathEffect());
            else
                NormalDeath();
        }
    }

    void NormalDeath()
    {
        Destroy(gameObject);
        if (ObjectToSpawn != null)
        {
            ObjectToSpawn.transform.position = transform.position + new Vector3 (0f, SpawnHeight, 0f);
            ObjectToSpawn.SetActive(true);
            GetComponent<SpawnCoin>().SpawnCoins(transform.position, 129);
        }
    }

    IEnumerator BigDeathEffect()
    {
        float timer = 0f;
        Vector3 targetScale = originalScale * scaleUpAmount;
        StartCoroutine(FlashEffect());

        while (timer < effectDuration)
        {
            timer += Time.deltaTime;
            float t = timer / effectDuration;
            transform.localScale = Vector3.Lerp(originalScale, targetScale, t);
            yield return null;
        }

        transform.localScale = originalScale; // reset lại scale nếu cần

        // Bật object và xoá con trâu
        if (ObjectToSpawn != null)
        {
            ObjectToSpawn.transform.position = transform.position + new Vector3(0, SpawnHeight, 0);
            ObjectToSpawn.SetActive(true);
        }

        Destroy(gameObject);
    }

    IEnumerator FlashEffect()
    {
        if (spriteRenderer == null) yield break;

        float flashTime = 0.05f;
        float totalTime = effectDuration;
        float elapsed = 0f;

        while (elapsed < totalTime)
        {
            spriteRenderer.color = Color.white;
            yield return new WaitForSeconds(flashTime);
            spriteRenderer.color = Color.black;
            yield return new WaitForSeconds(flashTime);
            elapsed += flashTime * 2;
        }

        spriteRenderer.color = Color.white; // reset màu
    }
    public void PlayMooingSound()
    {
        FindObjectOfType<Audio_Management>().Play_VFX_Sound(MooingSound, 1f);
    }
    public void SpawnCoins()
    {
        GetComponent<SpawnCoin>().SpawnCoins(transform.position, 100);
    }
}
