using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameResetOnStart : MonoBehaviour
{
    void Awake()
    {
        GameData.prevCoins = 0;
        GameData.CurrentHealth = -1; // để PlayerHealth tự full lại
    }
}
