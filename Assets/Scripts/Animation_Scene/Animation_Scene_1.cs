using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Animation_Scene_1 : MonoBehaviour
{
    [Header("Refs")]
    public CanvasGroup blackFade;
    public TextMeshProUGUI subtitleText;
    public Animator knightAnimator;
    public Transform knightTransform;
    public AudioSource sfxSource;
    public AudioSource voiceSource;
    public AudioClip windLoop;
    public AudioClip footStep;
    public AudioClip armor;
    
    public AudioClip voiceClip;
    public string nextSceneName = "";

    [Header("Timing (Seconds)")]
    public float fadeInStart = 1f;
    public float fadeInDuration = 1.5f;
    public float standTriggerTime = 5f;
    public float walkStartTime = 13f;
    public float voiceStartTime = 16f;
    public float endTime = 25f;

    [Header("Movement")]
    public float walkSpeed = 0.4f; // tốc độ đi chậm, cinematic style
    public float walkDuration = 2.5f; // thời gian đi

    private float timer;
    private bool fadedIn;
    private bool stoodUp;
    private bool startedWalking;
    private bool playedVoice;
    private bool ended;

    private float subtitleTimer;
    private int subtitleStep;

    private float walkTimer;
    private bool walking;

    public Transform DustPoint;
    public GameObject Dust;
    public GameObject landingDust;
    private bool isCrouch;
    private bool isRun;
    public GameObject firePet;
    private void Start()
    {
        timer = 0f;
        subtitleTimer = 0f;
        walkTimer = 0f;

        if (blackFade) blackFade.alpha = 1f;
        if (subtitleText) subtitleText.text = "";

        if (sfxSource && windLoop)
        {
            sfxSource.clip = windLoop;
            sfxSource.loop = true;
            sfxSource.Play();
        }
    }

    private void Update()
    {
        knightAnimator.SetBool("isDead", !isCrouch && !isRun);
        knightAnimator.SetBool("isCrouch", isCrouch);
        knightAnimator.SetBool("isRun", isRun);
        timer += Time.deltaTime;

        // Fade in
        if (timer > fadeInStart && !fadedIn)
        {
            float t = Mathf.Clamp01((timer - fadeInStart) / fadeInDuration);
            blackFade.alpha = Mathf.Lerp(1f, 0f, t);
            if (t >= 1f) fadedIn = true;
        }

        // Stand up
        if (timer >= standTriggerTime && !stoodUp)
        {
            isCrouch = true;
            
            stoodUp = true;
        }

        // Walk
        if (timer >= walkStartTime && !startedWalking)
        {
            isCrouch = false;
            isRun = true;
            
            startedWalking = true;
            walking = true;
            walkTimer = 0f;
        }

        if (walking)
        {
            walkTimer += Time.deltaTime;
            knightTransform.Translate(Vector2.right * walkSpeed * Time.deltaTime);
            if (walkTimer >= walkDuration)
            {
                walking = false;
                isRun = false;
            }
        }

        // Voice
        if (timer >= voiceStartTime && !playedVoice)
        {
            if (voiceSource && voiceClip)
                voiceSource.PlayOneShot(voiceClip);
            playedVoice = true;
            subtitleStep = 1;
            subtitleTimer = 0f;
        }

        // Subtitle logic
        if (playedVoice)
        {
            subtitleTimer += Time.deltaTime;

            if (subtitleStep == 1)
            {
                subtitleText.text = "Linh hồn ngươi... đã bị tước đoạt.";
                if (subtitleTimer > 3f)
                {
                    subtitleStep = 2;
                    subtitleTimer = 0f;
                }
            }
            else if (subtitleStep == 2)
            {
                subtitleText.text = "Nếu muốn sống, hãy đi tìm lại nó...";
                if (subtitleTimer > 3f)
                {
                    subtitleStep = 3;
                    subtitleTimer = 0f;
                }
                firePet.SetActive(true);
            }
            else if (subtitleStep == 3)
            {
                subtitleText.text = "... trước khi bóng tối nuốt chửng ngươi.";
                if (subtitleTimer > 3f)
                {
                    subtitleText.text = "";
                    subtitleStep = 0;
                }
            }
        }

        // End fade
        if (timer >= endTime && !ended)
        {
            blackFade.alpha = Mathf.MoveTowards(blackFade.alpha, 1f, Time.deltaTime * 2f);
            if (blackFade.alpha >= 1f)
            {
                ended = true;
                if (!string.IsNullOrEmpty(nextSceneName))
                    SceneManager.LoadScene(nextSceneName);
            }
        }
    }
    public void PlayerFootStepSound()
    {
        sfxSource.PlayOneShot(footStep);
    }
    public void PlayerArmorSound()
    {
        sfxSource.PlayOneShot(armor);
    }
    public void SpawnDust()
    {
        GameObject dust = Instantiate(Dust, DustPoint.position, Quaternion.identity);
        Destroy(dust, 0.6f);
    }
    public void SpawnLandingDust()
    {
        GameObject dust = Instantiate(landingDust, DustPoint.position, Quaternion.identity);
        Destroy(dust, 0.6f);
    }
}
