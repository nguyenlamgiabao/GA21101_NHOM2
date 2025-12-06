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

    [Header("Typewriter")]
    public AudioSource beepSource;
    public AudioClip beepClip;
    public float typeSpeed = 0.03f;
    public float skipHoldTime = 1.2f;

    [Header("Timing")]
    public float fadeInDuration = 2f;
    public float sitUpTime = 2f;
    public float standTime = 6f;
    public float voiceStartTime = 8f;

    private float timer;
    private bool fadedIn;
    private bool satUp;
    private bool stoodUp;

    // Typewriter state
    private string[] lines;
    private int lineIndex = 0;
    private bool isTyping = false;
    private bool skipAll = false;

    private int step = 0;
    public string nextSceneName;

    private bool ended = false;


    public GameObject Thoai;
    public GameObject enterText;

    [Header("Choice Buttons")]
    public GameObject buttonHome;
    public GameObject buttonFight;
    private bool waitingForChoice = false;
    private void Start()
    {
        if (blackFade) blackFade.alpha = 1f;
        subtitleText.text = "";
        timer = 0f;
        buttonHome.SetActive(false);
        buttonFight.SetActive(false);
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
            playerAnim.SetBool("isCrouch", true);
            satUp = true;
        }

        // Đứng dậy
        if (timer >= standTime && !stoodUp)
        {
            stoodUp = true;
            playerAnim.SetBool("isCrouch", false);
            playerAnim.SetTrigger("jump");
        }

        // Bắt đầu thoại
        if (timer >= voiceStartTime && step == 0)
        {
            Thoai.SetActive(true);
            enterText.SetActive(true);
            step = 1;
            StartDialogue();
            timer = 0f;
        }

        // Tutorial sau khi thoại xong
        if (step == 2)
        {
            TutorialTransition();
        }

        HandleDialogueInput();
    }

    // ----------------------------------------------------------
    // ==========  TYPEWRITER  ==================================
    // ----------------------------------------------------------

    void StartDialogue()
    {
        // Thoại mới – vibe dark fantasy
        lines = new string[]
        {
            "Elenor: Cậu tỉnh rồi à...",
            "Bạn: Cô....cô đã...",
            "Elenor: Tôi chết rồi...",
            "Elenor: Cậu nặng thật đấy, mang cậu vào đây tốn không ít sức của tôi đâu.",
            "Elenor: Giờ tôi không còn nhiều thời gian nữa.",
            "Elenor: Cậu sẽ trả thù cho tôi chứ?",
            "Bạn: Đây là việc tôi phải làm!",
            "Elenor: Hehe.....Cậu bị rút mất 3 phần linh hồn rồi. May là vẫn còn 1 mảnh ở lại nếu không cậu cũng đã chết.",
            "Elenor: Cảm ơn vì quyết tâm của cậu. Nhưng nếu không được thì hãy rời đi đi.",
            "Elenor: Tạm biệt!"
        };

        lineIndex = 0;
        subtitleText.text = "";
        
        StartCoroutine(TypeLine());
    }

    IEnumerator TypeLine()
    {
        isTyping = true;
        subtitleText.text = "";

        foreach (char c in lines[lineIndex])
        {
            if (skipAll) yield break;

            subtitleText.text += c;

            if (beepClip != null)
                beepSource.PlayOneShot(beepClip);

            yield return new WaitForSeconds(typeSpeed);
        }

        isTyping = false;


        // Khi đến dòng lựa chọn
        if (lineIndex == 8 && !waitingForChoice && !skipAll)
        {
            waitingForChoice = true;
            ShowChoiceButtons();
            yield break; // dừng không cho type tiếp
        }
    }

    void HandleDialogueInput()
    {
        if (step != 1 || lines == null || skipAll) return;

        // Khóa Enter khi đang ở dòng lựa chọn
        if (lineIndex == 8) return;

        // Nếu đang chờ lựa chọn, không nhận input Enter nữa
        if (waitingForChoice) return;

        // Giữ Space để skip toàn bộ
        if (Input.GetKey(KeyCode.Space))
        {
            skipHoldTime -= Time.deltaTime;
            if (skipHoldTime <= 0)
            {
                skipAll = true;
                subtitleText.text = "";
                DialogueFinished();
                return;
            }
        }
        else skipHoldTime = 1.2f;

        // Enter → tua nhanh → Enter nữa → sang câu kế
        if (Input.GetKeyDown(KeyCode.Return))
        {
            if (isTyping)
            {
                StopAllCoroutines();
                subtitleText.text = lines[lineIndex];
                isTyping = false;
            }
            else
            {
                lineIndex++;
                if (lineIndex >= lines.Length)
                {
                    DialogueFinished();
                    return;
                }

                StartCoroutine(TypeLine());
            }
        }
    }
    void DialogueFinished()
    {
        subtitleText.text = "";
        step = 2;
    }

    // ----------------------------------------------------------
    // ==========  TRANSITION TO NEXT SCENE  ====================
    // ----------------------------------------------------------
    void TutorialTransition()
    {
        if (ended) return;

        blackFade.alpha = Mathf.MoveTowards(blackFade.alpha, 1f, Time.deltaTime * 2f);
        if (blackFade.alpha >= 1f)
        {
            ended = true;
            if (!string.IsNullOrEmpty(nextSceneName))
                SceneManager.LoadScene(nextSceneName);
        }
    }

    public void OnHomeButton()
    {
        // Tắt UI thoại
        Thoai.SetActive(false);
        enterText.SetActive(false);

        // Chuyển scene
            SceneManager.LoadScene("Menu");
    }

    void ShowChoiceButtons()
    {
        buttonHome.SetActive(true);
        buttonFight.SetActive(true);
    }

    public void OnFightButton()
    {
        buttonHome.SetActive(false);
        buttonFight.SetActive(false);

        waitingForChoice = false; // cho phép tiếp tục input
        lineIndex++; // nhảy sang dòng "Tạm biệt!"
        StartCoroutine(TypeLine());
    }
}
