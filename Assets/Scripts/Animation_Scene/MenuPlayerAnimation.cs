using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MenuPlayerAnimation : MonoBehaviour
{
    Animator animator;

    // List animation hợp cho menu
    string[] menuAnimations = new string[]
    {
        //"idle",
        //"attack",
        //"jump",
        //"pray",
        //"crouch",
        //"health"
        "pray"
    };

    float timer;
    public float changeAnimTime = 3f;

    void Start()
    {
        animator = GetComponent<Animator>();
        PlayRandomMenuAnim();
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= changeAnimTime)
        {
            PlayRandomMenuAnim();
            timer = 0f;
        }
    }

    void PlayRandomMenuAnim()
    {
        //int rand = Random.Range(0, menuAnimations.Length);
        //animator.Play(menuAnimations[rand]);
        animator.Play("pray");
    }
}
