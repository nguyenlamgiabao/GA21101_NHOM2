using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class crow : MonoBehaviour
{
    [Header("References")]
    public Animator animator;
    public AudioSource audioSource;


    [Header("Audio Clips")]
    public AudioClip cawClip;
    public AudioClip flapClip;


    [Header("Timing / Behavior")]
    public float minDelay = 2f;
    public float maxDelay = 6f;


    [Header("Chances (0→1)")]
    [Range(0f, 1f)] public float probBow = 0.2f;
    [Range(0f, 1f)] public float probTurn = 0.25f;
    [Range(0f, 1f)] public float probCaw = 0.35f;
    [Range(0f, 1f)] public float probFlap = 0.3f;


    [Header("Caw Spawn – theo hướng quạ")]
    public GameObject cawObject; // prefab triệu hồi khi Caw
    public Transform cawSpawnPoint; // vị trí spawn (optional)
    public float cawOffset = 0.5f; // offset theo hướng mặt


    bool isRunning = false;


    void Reset()
    {
        animator = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
    }


    void Awake()
    {
        if (animator == null) animator = GetComponent<Animator>();
        if (audioSource == null) audioSource = GetComponent<AudioSource>();


        audioSource.playOnAwake = false;
        audioSource.loop = false;
    }


    void Start()
    {
        StartBehavior();
    }


    public void StartBehavior()
    {
        if (isRunning) return;
        isRunning = true;
        StartCoroutine(BehaviorLoop());
    }


    IEnumerator BehaviorLoop()
    {
        while (isRunning)
        {
            yield return new WaitForSeconds(Random.Range(minDelay, maxDelay));


            float r = Random.value;


            if (r < probCaw) DoCaw();
            else if (r < probCaw + probFlap) DoFlap();
            else if (r < probCaw + probFlap + probTurn) DoTurnHead();
            else if (r < probCaw + probFlap + probTurn + probBow) DoBow();
        }
    }


    // ------------------ ACTIONS ------------------
    public void DoCaw()
    {
        animator.SetTrigger("caw");
        if (cawClip) audioSource.PlayOneShot(cawClip);


        if (cawObject)
        {
            float dir = transform.localScale.x >= 0 ? 1f : -1f;
            Vector3 basePos = cawSpawnPoint ? cawSpawnPoint.position : transform.position;
            Vector3 spawnPos = basePos + new Vector3(cawOffset * dir, 0f, 0f);
            Quaternion rot = dir == 1 ? Quaternion.identity : Quaternion.Euler(0, 180, 0);


            Instantiate(cawObject, spawnPos, rot);
        }
    }


    public void DoFlap()
    {
        animator.SetTrigger("flap");
        if (flapClip) audioSource.PlayOneShot(flapClip);
    }


    public void DoTurnHead()
    {
        animator.SetTrigger("turn");
    }


    public void DoBow()
    {
        animator.SetTrigger("bow");
    }
}
