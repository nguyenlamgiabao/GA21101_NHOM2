using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Attack : MonoBehaviour
{
    private Animator animator;

    void Awake()
    {
        animator = GetComponent<Animator>();
    }
    void Update()
    {
        //GetRandomAttackNumber();
    }

    //void GetRandomAttackNumber()
    //{
    //    // Sử dụng randomAttack để chọn animation tấn công ngẫu nhiên
    //    if (!animator.GetCurrentAnimatorStateInfo(0).IsTag("Attack"))
    //    {
    //        int randomAttack = Random.Range(1, 4);
    //        animator.SetTrigger("Attack" + randomAttack);
    //    }
    //}
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.GetComponent<PlayerHealth>().PlayerTakeDamage(FindAnyObjectByType<EnemyAI>().GetDamage());
        }
    }
}
