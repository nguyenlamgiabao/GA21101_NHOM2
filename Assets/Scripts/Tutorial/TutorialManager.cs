using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class TutorialManager : MonoBehaviour
{
    public static TutorialManager instance;

    public TutorialStep[] steps;

    public GameObject tutorialPanel;

    [Header("UI của Tutorial")]
    public Image iconLeftUI;
    public GameObject plusSymbol;
    public Image iconRightUI;
    public TextMeshProUGUI tutorialText;

    public GameObject[] Panels;
    public GameObject curPositionPanel;

    private int currentStep = 0;
    private bool actionCompleted = false;  // làm xong hành động nhưng chưa tới trigger

    private void Awake()
    {
        instance = this;
    }

    void Start()
    {
        ShowStep(currentStep);
    }

    void Update()
    {
        tutorialPanel.transform.position = curPositionPanel.transform.position;


        if (currentStep >= steps.Length) return;

        TutorialStep step = steps[currentStep];

        if (!actionCompleted)
            CheckAction(step);
    }

    // --- Kiểm tra người chơi thực hiện hành động ---
    void CheckAction(TutorialStep step)
    {
        if (Input.GetKeyDown(step.keyToPress))
            step.pressedKey1 = true;

        if (step.keyToPress1 != KeyCode.None && Input.GetKeyDown(step.keyToPress1))
            step.pressedKey2 = true;

        bool actionOK =
            (step.keyToPress1 == KeyCode.None && step.pressedKey1) ||
            (step.pressedKey1 && step.pressedKey2);

        if (actionOK)
        {
            actionCompleted = true;
            tutorialPanel.SetActive(false); // ẨN tutorial sau khi hoàn thành hành động
        }
    }

    // --- Trigger gọi hàm này ---
    public void TriggerNextStep(int stepIndex)
    {
        if (stepIndex == currentStep && actionCompleted)
        {
            NextStep();
        }
    }

    void ShowStep(int index)
    {
        actionCompleted = false;

        TutorialStep step = steps[index];
        step.pressedKey1 = false;
        step.pressedKey2 = false;

        tutorialPanel.SetActive(true);

        iconRightUI.sprite = step.icon1;
        iconRightUI.gameObject.SetActive(true);

        if (step.keyToPress1 != KeyCode.None)
        {
            iconLeftUI.sprite = step.icon;
            iconLeftUI.gameObject.SetActive(true);
            plusSymbol.SetActive(true);
            Panels[0].SetActive(true);
            Panels[1].SetActive(true);
        }
        else
        {
            iconLeftUI.gameObject.SetActive(false);
            plusSymbol.SetActive(false);
            Panels[0].SetActive(false);
            Panels[1].SetActive(false);
        }

        tutorialText.text = step.text;
    }

    void NextStep()
    {
        currentStep++;

        if (currentStep >= steps.Length)
        {
            tutorialPanel.SetActive(false);
            return;
        }

        ShowStep(currentStep);
    }
}
