using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerDenfence : MonoBehaviour
{
    public float PlayerDefence = 0f;

    public float TiLeGiuaDefenceVaDefencePercent = 0.5f;

    public void SetPlayerDefence(float Percent)
    {
        PlayerDefence = Percent;
    }
    public float GetPlayerDefence()
    {
        return PlayerDefence;
    }
    public float GetPlayerDefencePerCent()
    {
        return PlayerDefence * TiLeGiuaDefenceVaDefencePercent;
    }
}
