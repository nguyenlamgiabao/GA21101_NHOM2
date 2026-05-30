using System.Collections;
using System.Collections.Generic;
using Cinemachine;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MoDau : MonoBehaviour
{
    [Header("Screen Effects")]

    public CanvasGroup fadeCanvas; // gán 1 CanvasGroup full màn hình đen, alpha = 0
    [Header("Refs")]
    public Player player;
    public PlayerAttack PlayerAttack;
    public PlayerRolling playerRolling;
    public PlayerJump PlayerJump;
    public PlayerHealth PlayerHealth;
    public BossCutScene boss;
    public ElenorController elenor;

    public DialogueUI dialogue;

    public CinemachineVirtualCamera cam;
    public bool isDoneTalk = false;

    public GameObject PlayerHealthBar;
    public GameObject bossBar;

    public float oldCamSize;
    [Header("Soul Prefabs")]
    //public GameObject playerSoul;
    //public GameObject elenorSoul;
    //public GameObject[] soulPieces;

    [Header("Next Scene")]
    public string nextScene;

    bool isCutsceneStarted = false;
    public CinemachineConfiner2D confiner;
    float t = 0f;
    bool startZoom = false;
    private void Start()
    {
        oldCamSize = cam.m_Lens.OrthographicSize;
        player = FindAnyObjectByType<Player>();
        PlayerAttack = FindAnyObjectByType<PlayerAttack>();
        playerRolling = FindAnyObjectByType<PlayerRolling>();
        PlayerJump = FindAnyObjectByType<PlayerJump>();
        PlayerHealth = FindAnyObjectByType<PlayerHealth>();
    }
    private void Update()
    {
        if (isDoneTalk)
        {
            startZoom = true;
            isDoneTalk = false; // để nó không reset t hoài
            t = 0f;
        }

        if (startZoom)
        {
            float duration = 3f;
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
        // Lock controls
        LockAll();

        // Dialogue
        cam.Follow = player.transform;
        cam.m_Lens.OrthographicSize = 0.5f;
        confiner.InvalidateCache();
        yield return dialogue.Show("Bạn", "Ta… ta không ngờ lại có một người anh như ngươi…");
        cam.Follow = boss.transform;
        yield return dialogue.Show("Anh trai", "Mày không còn là em tao nữa...");
        yield return dialogue.Show("Anh trai", "Chỉ cần hấp thụ linh hồn mày tao sẽ bất bại!");
        cam.Follow = elenor.transform;
        yield return dialogue.Show("Elenor", "Không được! Chúng ta sẽ ngăn cản ngươi!");
        cam.Follow = player.transform;
        isDoneTalk = true;
        confiner.InvalidateCache();
        yield return dialogue.Show("Hướng dẫn", "Ấn chuột trái để tấn công. A D di chuyển. Bấm 1, 2 hoặc 3 để sử dụng kĩ năng.");

        // Unlock controls
        UnlockAll();

        // Bật AI boss
        boss.EnableAI(true);
    }

    // Lock player, boss, elenor
    void LockAll()
    {
        player.enabled = false;
        playerRolling.enabled = false;
        PlayerAttack.enabled = false;
        PlayerJump.enabled = false;
        PlayerHealth.enabled = false;
        player.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
        player.GetComponent<Animator>().SetBool("isRun", false);

        boss.enabled = false;
        boss.EnableAI(false);

        elenor.enabled = false;
        elenor.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
        elenor.GetComponent<Animator>().Play("idle");

        bossBar.SetActive(false);
        PlayerHealthBar.SetActive(false);
    }


    void UnlockAll()
    {
        player.enabled = true;
        playerRolling.enabled = true;
        PlayerAttack.enabled = true;
        PlayerJump.enabled = true;
        PlayerHealth.enabled = true;
        boss.enabled = true;
        elenor.enabled = true;

        bossBar.SetActive(true);
        PlayerHealthBar.SetActive(true);
    }



    public IEnumerator BossDeathCutscene()
    {
        // Lock tất cả
        LockAll();

        // Dialogue
        cam.Follow = boss.transform;
        cam.m_Lens.OrthographicSize = 0.5f;
        confiner.InvalidateCache();
        yield return dialogue.Show("Anh trai", "Đợi! Đợi đã… tha cho ta! Chúng ta vẫn là gia đình…");
        cam.Follow = elenor.transform;
        yield return dialogue.Show("Elenor", "Đừng tin hắn! Hắn lừa đấy!");
        cam.Follow = player.transform;
        yield return dialogue.Show("Bạn", "Được! Đi đi!...");
        cam.Follow = boss.transform;
        yield return dialogue.Show("Anh trai", "Hehe ta đùa thôi.");
        isDoneTalk = true;
        yield return new WaitForSeconds(1.5f);

        // Boss đâm Elenor
        boss.PlayStabElenor();
        yield return new WaitForSeconds(0.5f);

        // Elenor chết
        elenor.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
        elenor.GetComponent<Animator>().Play("dead");
        elenor.enabled = false;

        yield return new WaitForSeconds(0.5f);

        cam.Follow = player.transform;
        // Boss chạy ra khỏi khung hình
        boss.EnableAI(false);
        Vector3 offscreenPos = boss.transform.position + new Vector3(10f, 0, 0);

        float duration = 1.5f;
        Vector3 startPos = boss.transform.position;
        float t = 0f;
        player.enabled = false;
        playerRolling.enabled = false;
        PlayerAttack.enabled = false;
        PlayerJump.enabled = false;
        PlayerHealth.enabled = false;
        while (t < duration)
        {
            boss.transform.position = Vector3.Lerp(startPos, offscreenPos, t / duration);
            Vector3 lo = boss.transform.localScale;
            lo.x = Mathf.Abs(lo.x);
            boss.transform.localScale = lo;
            boss.GetComponent<Animator>().Play("run");
            t += Time.deltaTime;
            yield return null;
        }
        boss.transform.position = offscreenPos;

        // Player crouch animation

        yield return new WaitForSeconds(0.5f);

        // Fade to black 
        if (fadeCanvas != null)
        {
            float fadeDuration = 1f;
            float timer = 0f;
            while (timer < fadeDuration)
            {
                fadeCanvas.alpha = timer / fadeDuration;
                timer += Time.deltaTime;
                yield return null;
            }
            fadeCanvas.alpha = 1f; // đảm bảo full black
        }

        yield return new WaitForSeconds(0.5f);

        // Chuyển scene
        SceneManager.LoadScene(nextScene);
    }
}
