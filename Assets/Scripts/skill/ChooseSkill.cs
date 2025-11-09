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
        rb.velocity = new Vector2(dir * fireBallSpeed, rb.velocity.y);
        
    }

}
