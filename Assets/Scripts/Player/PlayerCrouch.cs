using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCrouch : MonoBehaviour
{
    [Header("Crouch")]
    private bool isCrouch;
    private bool SetSpeed;
    bool isClimbing, isWallGrab;
    Animator animator;
    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if (GetComponent<PlayerHealth>().GetDeadStatus()) { return; }
        isClimbing = GetComponent<PlayerClimbing>().GetClimbStatus();
        isWallGrab = GetComponent<WallJump>().GetWallJumpStatus();

        Player_Crouch();
    }
    void Player_Crouch()
    {

        animator.SetBool("isCrouch", Input.GetKey(KeyCode.LeftShift));
        if (Input.GetKeyDown(KeyCode.LeftShift) && !isClimbing && !isWallGrab)
        {
            isCrouch = true;
            GetComponent<Player>().SetPlayerSpeed(0f);
        }
        else if (!Input.GetKey(KeyCode.LeftShift))
        {
            isCrouch = false;
            GetComponent<Player>().SetPlayerSpeed(GetComponent<Player>().GetOldSpeed());
        }
    }
    public bool GetCrouchStatus()
    {
        return isCrouch;
    }
}
