using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TurnOnWhenEnemyDie : MonoBehaviour
{
    public AllEnemyHealth allEnemyHealth;
    public GameObject ObjectToTurnOn;
    private void Start()
    {
        allEnemyHealth = GetComponent<AllEnemyHealth>();
    }
    private void Update()
    {
        if (allEnemyHealth.Health <= 0)
        {
            ObjectToTurnOn.SetActive(true);
        }
    }
}
