using System.Collections;
using System.Collections.Generic;
using Cinemachine;
using UnityEngine;

public class TalkBeforeCombat : MonoBehaviour
{
    [Header("Refs")]
    public Player player;
    public PlayerAttack playerAttack;
    public PlayerRolling playerRolling;
    public PlayerJump playerJump;
    public PlayerHealth playerHealth;
    public bossPhase1Script boss;

    public DialogueUI dialogue;

    public CinemachineVirtualCamera cam;
    public CinemachineConfiner2D confiner;

    public GameObject playerHealthBar;
    public GameObject bossBar;

    bool isCutsceneStarted = false;
    bool startZoom = false;
    float t = 0f;

    float oldCamSize;

    void Start()
    {
        oldCamSize = cam.m_Lens.OrthographicSize;

        player = FindAnyObjectByType<Player>();
        playerAttack = FindAnyObjectByType<PlayerAttack>();
        playerRolling = FindAnyObjectByType<PlayerRolling>();
        playerJump = FindAnyObjectByType<PlayerJump>();
        playerHealth = FindAnyObjectByType<PlayerHealth>();
        boss = FindAnyObjectByType<bossPhase1Script>();

    }

    void Update()
    {
        if (startZoom)
        {
            float duration = 2.5f;
            t += Time.deltaTime;

            cam.m_Lens.OrthographicSize =
                Mathf.Lerp(cam.m_Lens.OrthographicSize, 2f, t / duration);

            confiner.InvalidateCache();

            if (t >= duration)
                startZoom = false;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !isCutsceneStarted)
        {
            isCutsceneStarted = true;
            StartCoroutine(IntroCutscene());
        }
    }

    IEnumerator IntroCutscene()
    {
        LockAll();

        cam.Follow = player.transform;
        //cam.m_Lens.OrthographicSize = 0.5f;
        confiner.InvalidateCache();

        yield return dialogue.Show("Bạn",
            "Ta đã đi qua đủ địa ngục… chỉ để đứng trước mặt ngươi.");

        cam.Follow = boss.transform;

        yield return dialogue.Show("Anh trai",
            "Vậy là mày vẫn sống.");

        yield return dialogue.Show("Anh trai",
            "Tao tưởng mày đã bỏ cuộc rồi.");

        cam.Follow = player.transform;

        yield return dialogue.Show("Bạn",
            "Bây giờ ta chỉ muốn tiêu diệt ngươi!");

        yield return dialogue.Show("Bạn",
            "Thứ đứng ở đây bây giờ… chỉ là thù hận.");

        cam.Follow = boss.transform;

        yield return dialogue.Show("Anh trai",
            "Ta đã được ban sức mạnh và tha chết nếu giết họ.");

        yield return dialogue.Show("Anh trai",
            "Tao chọn sống.");

        cam.Follow = player.transform;

        yield return dialogue.Show("Bạn",
            "Ngươi chỉ là một kẻ hèn hạ.");

        yield return dialogue.Show("Bạn",
            "Ngày ngươi giết cha và mẹ ngươi đã không còn là con người nữa!");

        cam.Follow = boss.transform;

        yield return dialogue.Show("Anh trai",
            "Vậy thì tới đi.");

        yield return dialogue.Show("Anh trai",
            "Tao sẽ treo xác mày cho vương quốc này xem.");

        // Kết thúc thoại → zoom nhẹ → mở combat
        //startZoom = true;
        //t = 0f;

        UnlockAll();

    }

    void LockAll()
    {
        player.GetComponent<Animator>().Play("isIdle");
        boss.GetComponent<Animator>().Play("idle");
        boss.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;

        player.enabled = false;
        playerRolling.enabled = false;
        playerAttack.enabled = false;
        playerJump.enabled = false;
        playerHealth.enabled = false;

        player.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
        player.GetComponent<Animator>().SetBool("isRun", false);

        boss.enabled = false;

        bossBar.SetActive(false);
        playerHealthBar.SetActive(false);
    }

    void UnlockAll()
    {
        player.enabled = true;
        playerRolling.enabled = true;
        playerAttack.enabled = true;
        playerJump.enabled = true;
        playerHealth.enabled = true;

        boss.enabled = true;

        bossBar.SetActive(true);
        playerHealthBar.SetActive(true);
    }
}
