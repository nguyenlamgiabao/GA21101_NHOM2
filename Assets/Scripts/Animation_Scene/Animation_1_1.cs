using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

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
    public RectTransform dialogueBox;
    public float maxWidth = 600f;
    private string[] lines;
    private int lineIndex = 0;
    private bool isTyping = false;
    private bool skipAll = false;

    private int step = 0;
    public string nextSceneName;

    private bool ended = false;


    public GameObject Thoai;
    public GameObject enterText;
    public GameObject spaceText;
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
            spaceText.SetActive(true);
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
                "???: Ồ... Cuối cùng ngươi cũng đã tỉnh dậy rồi.",
                "Bạn: Grr grr.",
                "Bạn: ...",
                "???: Ngươi đang hỏi tên ta à? Ta tên là Elenor.",
                "Elenor: Ngươi có cảm thấy khác lạ không?",
                "(Bạn cảm thấy trống rỗng)",
                "Elenor: Linh hồn của ngươi đã bị tước đoạt.",
                "Bạn: A...i...Ai?",
                "Elenor: Đã từ rất lâu rồi.",
                "Elenor: Ngày xửa ngày xưa.",
                "Bạn: Zzzz",
                "Elenor: Nói chung là ta bị hắn phong ấn ở đây vào nhiều năm trước." +
                "Giờ ta sẽ đưa 1 phần linh hồn của ta cho ngươi.",
                "Elenor: Chỉ cần ngươi tiêu diệt hắn là được."
            //1 2 7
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
            subtitleText.text += c;

            yield return null; // chờ TMP tính wrap

            ResizeBoxToText();

            if (beepClip != null && lineIndex != 1 && lineIndex != 2 && lineIndex != 5)
                beepSource.PlayOneShot(beepClip);

            yield return new WaitForSeconds(typeSpeed);
        }

        isTyping = false;
    }


    void ResizeBoxToText()
    {
        // bắt TMP update
        LayoutRebuilder.ForceRebuildLayoutImmediate(subtitleText.rectTransform);

        // Tính chiều cao cần thiết
        Vector2 preferred = subtitleText.GetPreferredValues(subtitleText.text, maxWidth, 0f);

        float height = preferred.y + 150f; // padding 20 top/bot

        // Chỉ chỉnh chiều cao, không chỉnh chiều rộng
        dialogueBox.sizeDelta = new Vector2(maxWidth, height);
    }

    void HandleDialogueInput()
    {
        if (step != 1 || lines == null || skipAll) return;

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

                // In toàn bộ text ngay lập tức
                subtitleText.text = lines[lineIndex];
                isTyping = false;

                // FIX QUAN TRỌNG: Rebuild lại layout
                ResizeBoxToText();
                StartCoroutine(ForceRebuildNextFrame());

                return;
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

    IEnumerator ForceRebuildNextFrame()
    {
        yield return null; // chờ 1 frame để TMP tính lại wrap
        ResizeBoxToText();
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
}
