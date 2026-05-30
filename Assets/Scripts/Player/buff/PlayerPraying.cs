using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerPraying : MonoBehaviour
{
    [Header("Pray")]
    private bool isPraying;
    [SerializeField] float Damage_Blessing = 1.3f;
    [SerializeField] float Damage_Blessing_Root;
    [SerializeField] private float currentBlessingTime;
    [SerializeField] private float blessingTime;
    [SerializeField] private float currentPrayCD;
    [SerializeField] private float PrayCD;
    [SerializeField] private float PrayingTime;
    [SerializeField] private float currentPrayingTime;


    Animator animator;
    Rigidbody2D rb;
    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();
        Damage_Blessing_Root = 1f;
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (GetComponent<PlayerHealth>().GetDeadStatus()) { return; }
        PlayerPray();
    }
    void PlayerPray()
    {

        float dmgwithoutBlessing = 1f;
        if (Input.GetKeyDown(KeyCode.P) && currentPrayCD <= 0 && !GetComponent<PlayerClimbing>().GetClimbStatus() && !GetComponent<WallJump>().GetWallJumpStatus())
        {
            rb.linearVelocity = Vector2.zero;
            animator.SetBool("isRun", false);
            animator.SetTrigger("pray");

            isPraying = true;
            Damage_Blessing_Root = Damage_Blessing;
            currentBlessingTime = blessingTime;
            currentPrayCD = PrayCD;
            currentPrayingTime = PrayingTime;
        }
        if (currentPrayingTime > 0f)
        {
            currentPrayingTime -= Time.deltaTime;
        }
        if (currentPrayingTime <= 0f)
        {
            isPraying = false;
        }

        if (currentPrayCD > 0f)
        {
            currentPrayCD -= Time.deltaTime;
        }

        if (currentBlessingTime > 0f)
        {
            currentBlessingTime -= Time.deltaTime;
        }
        if (currentBlessingTime <= 0f)
        {
            Damage_Blessing_Root = dmgwithoutBlessing;
        }
    }
    public float GetBelssingDamage()
    {
        return Damage_Blessing_Root;
    }
    public bool GetPrayingStatus()
    {
        return isPraying;
    }
}
