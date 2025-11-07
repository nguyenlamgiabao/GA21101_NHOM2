using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnParticle : MonoBehaviour
{
    public GameObject FlamePrefabs;
    public Transform FlamePoint;

    [Header("Dust control")]
    public GameObject dustPrefab_Run;
    public Transform dustPoint;
    public GameObject dustPrefab_Jump;

    public int skillChoice;
    public GameObject FlameLight;
    public float timeLight;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (timeLight > 0f) { timeLight -= Time.deltaTime;}
        if (timeLight <= 0f) { FlameLight.SetActive(false); }
    }
    public void SpawnFlame()
    {
        if (FindObjectOfType<Chouse>() != null)
        {
            skillChoice = FindObjectOfType<Chouse>().GetSkillID();
        }
        if (skillChoice == 1)
        {
            GameObject dust = Instantiate(FlamePrefabs, FlamePoint.position, Quaternion.identity);
            Destroy(dust, 0.6f);
        }
    }
    public void TurnOnFlameLight()
    {
        if (skillChoice == 1)
        {
            FlameLight.SetActive(true);
            timeLight = 0.1f;
        }
    }
    public void SpawnDust()
    {
        GameObject dust = Instantiate(dustPrefab_Run, dustPoint.position, Quaternion.identity);
        Destroy(dust, 0.6f);
    }
    public void SpawnLandingDust()
    { 
        GameObject dust = Instantiate(dustPrefab_Jump, dustPoint.position, Quaternion.identity);
        Destroy(dust, 0.9f);
    }
}
