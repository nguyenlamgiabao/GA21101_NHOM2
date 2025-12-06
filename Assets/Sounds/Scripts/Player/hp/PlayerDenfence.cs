using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;

public class PlayerDenfence : MonoBehaviour
{
    public float PlayerDefence = 0f;

    public float TiLeGiuaDefenceVaDefencePercent = 0.5f;

    public void SetPlayerDefence(float Amount)
    {
        PlayerDefence = Amount;
    }
    public float GetPlayerDefence()
    {
        float armorAmount = FindAnyObjectByType<StatPlayer>()?.GetArmorAmount() ?? 0f;
        return PlayerDefence + armorAmount;
    }
    public float GetPlayerDefencePerCent()
    {
        return GetPlayerDefence() * TiLeGiuaDefenceVaDefencePercent;
    }
}
