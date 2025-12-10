using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class DialogueUI : MonoBehaviour
{
    public GameObject panel;        // cái khung hội thoại
    public TMP_Text nameText;
    public TMP_Text dialogueText;
    public float typeSpeed = 0.02f;

    bool isTyping = false;
    bool skip = false;

    void Awake()
    {
        panel.SetActive(false);
    }

    public IEnumerator Show(string speaker, string content)
    {
        panel.SetActive(true);
        nameText.text = speaker;
        dialogueText.text = "";

        isTyping = true;
        skip = false;

        // gõ từng ký tự
        foreach (char c in content)
        {
            if (skip) break;
            dialogueText.text += c;
            yield return new WaitForSeconds(typeSpeed);
        }

        // Nếu skip ⇒ hiện full ngay
        dialogueText.text = content;
        isTyping = false;

        // chờ người chơi bấm tiếp
        yield return new WaitUntil(() => Input.GetKeyDown(KeyCode.Return) || Input.GetMouseButtonDown(0));

        panel.SetActive(false);
    }

    void Update()
    {
        // nếu đang gõ mà player bấm ⇒ skip
        if (isTyping &&
            (Input.GetKeyDown(KeyCode.Return) || Input.GetMouseButtonDown(0)))
        {
            skip = true;
        }
    }
}
