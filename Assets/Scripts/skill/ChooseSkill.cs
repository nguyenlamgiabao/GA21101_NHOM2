using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Chouse : MonoBehaviour
{
    [SerializeField] private int skill;
    private int SkillID = -1;
    //skill 1
    private float damageBuffSkill1 = 1f;
    //skill 2
    public GameObject fireBallPrefab;
    public Transform firePoint;
    public float fireBallSpeed;
    public float currentSkill2CD;
    public float skill2CD;


    // Skill 3
    [Header("Skill 3")]
    public bool skill3Active = false;       // đang bật chiêu
    public float skill3Duration = 5f;       // tồn tại 5 giây
    public float skill3Timer = 0f;

    public float skill3Cooldown = 30f;      // CD 30s
    public float skill3CDTimer = 0f;

    public GameObject skill3Prefab;
    public int mapLevel;
    private void Update()
    {
        skillPlay();
    }
    public int GetSkillID()
    {
        return SkillID;
    }
    public float GetDamageBuff()
    {
        return damageBuffSkill1;
    }
    void skillPlay()
    {
        if (mapLevel == 0 || mapLevel >= 1)
        {
            skill1();
        }
        if (mapLevel == 0 || mapLevel >= 2)
        {
            skill2();
        }
        if (mapLevel == 0 || mapLevel >= 3)
        {
            skill3();
        }
    }
    public void skill1()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            SkillID = SkillID != 1 ? 1 : -1;
        }
            //flame slash
        if (SkillID == 1)
        {
            damageBuffSkill1 = 1.2f;
        }
        else if(SkillID != 1)
        {
            damageBuffSkill1 = 1f;
        }
    }
    public void skill2()
    {
        if (currentSkill2CD > 0f)
        {
            currentSkill2CD -= Time.deltaTime;
        }
        if (Input.GetKeyDown(KeyCode.Alpha2) && currentSkill2CD <= 0f)
        {
            FireBallShoot();
            currentSkill2CD = skill2CD;
        }
    }
    void FireBallShoot()
    {
        if (fireBallPrefab == null || firePoint == null) return;

        // tạo object fire ball 
        // bắn theo hướng forward của firePoint (trong 2D thường dùng right)
        
        GameObject arrow = Instantiate(fireBallPrefab, firePoint.position, firePoint.rotation);
        
        // lấy hoặc thêm Rigidbody2D và đặt velocity
        Rigidbody2D rb = arrow.GetComponent<Rigidbody2D>();
        if (rb == null) rb = arrow.AddComponent<Rigidbody2D>();

        rb.gravityScale = 0f;

        int dir = FindAnyObjectByType<Player>().GetPlayerFace();
        arrow.transform.localScale = new Vector3(Mathf.Abs(arrow.transform.localScale.x) * dir, arrow.transform.localScale.y, arrow.transform.localScale.z);
        rb.linearVelocity = new Vector2(dir * fireBallSpeed, rb.linearVelocity.y);
        
    }

    void skill3()
    {
        // Cooldown
        if (skill3CDTimer > 0f)
        {
            skill3CDTimer -= Time.deltaTime;
        }

        // Ấn phím 3 để bật chiêu
        if (Input.GetKeyDown(KeyCode.Alpha3) && !skill3Active && skill3CDTimer <= 0f)
        {
            skill3Active = true;
            skill3Timer = skill3Duration;   // reset 5s
        }

        // Nếu đang bật chiêu → đếm thời gian
        if (skill3Active)
        {
            skill3Timer -= Time.deltaTime;

            // Hết 5 giây → tắt + bắt cooldown
            if (skill3Timer <= 0f)
            {
                skill3Active = false;
                skill3CDTimer = skill3Cooldown;   // CD = 30
            }
        }
    }


    public void Skill3_Spawn_ByAnimEvent()
    {
        if (!skill3Active) return;  // chỉ spawn khi chiêu đang bật

        if (skill3Prefab == null || firePoint == null) return;

        // bắn prefab theo hướng mặt player
        int dir = FindAnyObjectByType<Player>().GetPlayerFace();

        GameObject obj = Instantiate(skill3Prefab, firePoint.position, Quaternion.identity);

        Rigidbody2D rb = obj.GetComponent<Rigidbody2D>();
        if (rb == null) rb = obj.AddComponent<Rigidbody2D>();

        rb.gravityScale = 0f;
        rb.linearVelocity = new Vector2(dir * 10f, 0); // chỉnh tốc độ tuỳ bạn

        // lật object theo hướng
        obj.transform.localScale = new Vector3(
            Mathf.Abs(obj.transform.localScale.x) * dir,
            obj.transform.localScale.y,
            obj.transform.localScale.z
        );
    }
}
