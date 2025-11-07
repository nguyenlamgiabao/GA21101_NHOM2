using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

public class Animation_1_1 : MonoBehaviour
{
    [Header("Refs")]
    public CanvasGroup blackFade;
    public TextMeshProUGUI subtitleText;
    public Animator playerAnim;
    public AudioSource voiceSource;
    public AudioClip[] voiceClips; // 0: intro1, 1: intro2
    

    [Header("Timing")]
    public float fadeInDuration = 2f;
    public float sitUpTime = 2f;
    public float standTime = 6f;
    public float voiceStartTime = 8f;

    private float timer;
    private bool fadedIn;
    private bool satUp;
    private bool stoodUp;
    private int step = 0; // 0 = cinematic, 1+ = tutorial steps
    private bool allDone;


    public string nextSceneName;
    private void Start()
    {
        if (blackFade) blackFade.alpha = 1f;
        subtitleText.text = "";
        timer = 0f;
    }

    private void Update()
    {
        timer += Time.deltaTime;
        
        // Fade in màn hình
        if (!fadedIn)
        {
            blackFade.alpha = Mathf.MoveTowards(blackFade.alpha, 0f, Time.deltaTime / fadeInDuration);
            if (blackFade.alpha <= 0f) fadedIn = true;
        }

        // Kỵ sĩ ngồi dậy
        if (timer >= sitUpTime && !satUp)
        {
            playerAnim.SetBool("isCrouch", !stoodUp);
            satUp = true;
        }

        // Đứng dậy
        if (timer >= standTime && !stoodUp)
        {
            stoodUp = true;
            playerAnim.SetBool("isCrouch", false);
            playerAnim.SetTrigger("jump");
            
        }

        // Elenor bắt đầu nói
        if (timer >= voiceStartTime && step == 0)
        {
            step = 1;
            voiceSource.PlayOneShot(voiceClips[0]);
            subtitleText.text = "Ngươi đã tỉnh... ta là Elenor, linh hồn canh giữ nơi này.";
            timer = 0f; // reset để tính lại mốc cho câu kế
        }

        // Sau khi nói 1 lúc thì hướng dẫn bắt đầu
        if (step == 1 && timer >= 5f)
        {
            voiceSource.PlayOneShot(voiceClips[1]);
            subtitleText.text = "Hãy nhớ lại cách chiến đấu...";
            step = 2;
            timer = 0f;
        }

        // Bắt đầu hướng dẫn
        if (timer > 2f && step == 2) TutorialStep();
    }

    private bool attackDone, crouchDone, crouchAttackDone, jumpDone, jumpAtkDone, healDone, rollDone, ended;

    private void TutorialStep()
    {
        // Cứ mỗi khi người chơi làm đúng thì chuyển câu subtitle tương ứng
        if (!attackDone)
        {
            subtitleText.text = "Ấn chuột trái để tấn công.";
            if (Input.GetMouseButtonDown(0))
            {
                playerAnim.SetTrigger("attack");
                attackDone = true;
            }
        }
        else if (!crouchDone)
        {
            subtitleText.text = "Giữ SHIFT để ngồi xuống.";
            if (Input.GetKey(KeyCode.LeftShift))
            {
                playerAnim.SetTrigger("isCrouch");
                crouchDone = true;
            }
        }
        else if (!crouchAttackDone)
        {
            subtitleText.text = "Giờ hãy ấn chuột để đánh ngồi.";
            if (Input.GetMouseButtonDown (0) && Input.GetKey(KeyCode.LeftShift))
            {
                playerAnim.SetTrigger("crouchattack");
                crouchAttackDone = true;
            }
        }
        else if (!jumpDone)
        {
            subtitleText.text = "Nhấn SPACE để nhảy.";
            if (Input.GetKeyDown(KeyCode.Space))
            {
                playerAnim.SetBool("isCrouch", false);
                playerAnim.SetTrigger("jump");
                jumpDone = true;
            }
        }
        else if (!jumpAtkDone)
        {
            subtitleText.text = "Nhấn S + click khi nhảy để đánh trên không.";
            if (Input.GetKey(KeyCode.S) && Input.GetMouseButtonDown(0))
            {
                playerAnim.SetTrigger("jumpattack");
                jumpAtkDone = true;
            }
        }
        else if (!healDone)
        {
            subtitleText.text = "Nhấn F để hồi máu.";
            if (Input.GetKeyDown(KeyCode.F))
            {
                playerAnim.SetTrigger("health");
                healDone = true;
            }
        }
        else if (!rollDone)
        {
            subtitleText.text = "Nhấn R để lăn tránh đòn.";
            if (Input.GetKeyDown(KeyCode.R))
            {
                playerAnim.SetTrigger("roll");
                rollDone = true;
            }
        }
        else if(!allDone)
        {
            subtitleText.text = "Tốt lắm... giờ hãy đi tìm lại linh hồn của ngươi.";
            if (!allDone)
            {
                allDone = true;
                Invoke("EndScene", 3f);
            }
        }
        else if (!ended)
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
}
