using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GateController : MonoBehaviour
{
    [Header("Enemy Settings")]
    public string enemyTag = "Enemy";

    [Header("Gate Settings")]
    public GameObject Portal;
    public Collider2D gateCollider;     // collider chặn đường
    public GameObject sealEffect;       // hiệu ứng phong ấn
    public GameObject warningText;      // UI cảnh báo
    public TextMeshProUGUI warningTextMeshProUI;


    public float timeShowPhongAnDaDuocGiai;
    [Header("Trigger Area")]
    public Collider2D triggerArea;      // vùng để hiện text khi bước vào

    bool gateOpened = false;

    void Start()
    {
        if (warningText) warningText.SetActive(false);

        // đảm bảo triggerArea là trigger
        if (triggerArea != null)
            triggerArea.isTrigger = true;
    }

    void Update()
    {
        if (timeShowPhongAnDaDuocGiai > 0f)
        {
            timeShowPhongAnDaDuocGiai -= Time.deltaTime;
        }
        if (gateOpened && timeShowPhongAnDaDuocGiai <= 0f)
        {
            warningTextMeshProUI.text = "";
            if (warningText) warningText.SetActive(false);
        }
        if (!gateOpened)
        {
            int aliveEnemies = GameObject.FindGameObjectsWithTag(enemyTag).Length;

            if (aliveEnemies == 0)
            {
                OpenGate();
                gateOpened = true;
            }
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !gateOpened)
        {
            if (warningText)
                warningText.SetActive(true);
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (warningText)
                warningText.SetActive(false);
        }
    }

    void OpenGate()
    {
        if (gateCollider) gateCollider.enabled = false;
        if (sealEffect) sealEffect.SetActive(false);
        if (warningText) warningText.SetActive(true);

        warningTextMeshProUI.text = "Phong ấn đã được giải! Hãy mau đi tìm lối ra.";
        timeShowPhongAnDaDuocGiai = 1f;
        if (Portal) Portal.SetActive(true);
    }
}
