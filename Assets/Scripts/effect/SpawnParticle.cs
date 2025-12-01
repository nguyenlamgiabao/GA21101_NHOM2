using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnParticle : MonoBehaviour
{
    public GameObject[] FlamePrefabs;
    public Transform FlamePoint;

    [Header("Dust control")]
    public GameObject dustPrefab_Run;
    public Transform dustPoint;
    public GameObject dustPrefab_Jump;

    public PlayerAttack PlayerAttack;
    
    public int skillChoice;

    public float ChiSoGiamKhiSpawn = 1f;


    private void Start()
    {
        PlayerAttack = GetComponent<PlayerAttack>();

    }
    public void SpawnFlame()
    {
        if (FindObjectOfType<Chouse>() != null)
        {
            skillChoice = FindObjectOfType<Chouse>().GetSkillID();
        }
        if (skillChoice == 1)
        {
            if (PlayerAttack.GetAttackCount() != 3 && PlayerAttack.GetAttackCount() == 1)
            {
                GameObject dust = Instantiate(FlamePrefabs[0], FlamePoint.position, Quaternion.identity);
                if (transform.localScale.x > 0)
                {
                    dust.transform.localScale = new Vector3(1f, 1f, 1f);
                }
                else if (transform.localScale.x < 0)
                {
                    dust.transform.localScale = new Vector3(-1f, 1f, 1f);
                }
                Destroy(dust, 0.1f);
            }
            else if( PlayerAttack.GetAttackCount() != 3 && PlayerAttack.GetAttackCount() != 1)
            {
                GameObject dust = Instantiate(FlamePrefabs[1], FlamePoint.position, Quaternion.identity);
                if (transform.localScale.x > 0)
                {
                    dust.transform.localScale = new Vector3(1f, 1f, 1f);
                }
                else if (transform.localScale.x < 0)
                {
                    dust.transform.localScale = new Vector3(-1f, 1f, 1f);
                }
                Destroy(dust, 0.1f);
            }
        }
    }
    public void SpawnDust()
    {
        if (GetComponent<PlayerJump>().GetGroundStatus())
        {
            GameObject dust = Instantiate(dustPrefab_Run, dustPoint.position, Quaternion.identity);
            dust.transform.localScale /= ChiSoGiamKhiSpawn;
            Destroy(dust, 0.6f);
        }
    }
    public void SpawnLandingDust()
    {
        if (GetComponent<PlayerJump>().GetGroundStatus())
        {
            GameObject dust = Instantiate(dustPrefab_Jump, dustPoint.position, Quaternion.identity);
            dust.transform.localScale /= ChiSoGiamKhiSpawn;
            Destroy(dust, 0.9f);
        }
    }
}
