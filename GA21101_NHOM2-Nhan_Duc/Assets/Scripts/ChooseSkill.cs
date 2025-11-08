using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Chouse : MonoBehaviour
{
    [SerializeField] private int skill;
    private int SkillID = -1;
    private int state = 0;
    public void setSkill()
    {
        if (state == 0)
        {
            SkillID = skill;
            state = 1;
        }
        else if (state == 1)
        {
            SkillID = -1;
            state = 0;
        }
    }
    public int GetSkillID()
    {
        return SkillID;
    }
}
