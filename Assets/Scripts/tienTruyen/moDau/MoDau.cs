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

    [Header("Soul Prefabs")]
    //public GameObject playerSoul;
    //public GameObject elenorSoul;
    //public GameObject[] soulPieces;

    [Header("Next Scene")]
    public string nextScene;

    bool isCutsceneStarted = false;

    private void Start()
    {
        player = FindAnyObjectByType<Player>();
        PlayerAttack = FindAnyObjectByType<PlayerAttack>();
        playerRolling = FindAnyObjectByType<PlayerRolling>();
        PlayerJump = FindAnyObjectByType<PlayerJump>();
        PlayerHealth = FindAnyObjectByType<PlayerHealth>();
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
        yield return dialogue.Show("Bạn", "Ta… ta không ngờ lại có một người anh như ngươi…");
        cam.Follow = boss.transform;
        yield return dialogue.Show("Boss", "Mày không còn là em tao nữa...");
        yield return dialogue.Show("Boss", "Chỉ cần hấp thụ linh hồn mày tao sẽ bất bại!");
        cam.Follow = elenor.transform;
        yield return dialogue.Show("Elenor", "Không được! Chúng ta sẽ ngăn cản ngươi!");
        cam.Follow = player.transform;
        yield return dialogue.Show("Chỉ dẫn", "Ấn chuột để tấn công. A D di chuyển.");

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
        player.GetComponent<Rigidbody2D>().velocity = Vector2.zero;
        player.GetComponent<Animator>().SetBool("isRun", false);

        boss.enabled = false;
        boss.EnableAI(false);

        elenor.enabled = false;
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
    }



    public IEnumerator BossDeathCutscene()
    {
        // Lock tất cả
        LockAll();

        // Dialogue
        yield return dialogue.Show("Boss", "Đợi! Đợi đã… tha cho ta! Chúng ta vẫn là gia đình…");
        yield return dialogue.Show("Elenor", "Đừng tin hắn! Hắn lừa đấy!");

        yield return new WaitForSeconds(1.5f);

        // Boss đâm Elenor
        boss.PlayStabElenor();
        yield return new WaitForSeconds(0.5f);

        // Elenor chết
        elenor.GetComponent<Animator>().Play("dead");
        elenor.enabled = false;

        yield return new WaitForSeconds(0.5f);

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

        // Fade to black kiểu chớp tắt (nhắm mắt)
        if (fadeCanvas != null)
        {
            float fadeDuration = 1f;
            float timer = 0f;
            while (timer < fadeDuration)
            {
                fadeCanvas.alpha = Mathf.Sin(timer / fadeDuration * Mathf.PI); // nhấp nháy kiểu chớp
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
