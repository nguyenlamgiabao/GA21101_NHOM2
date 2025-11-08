using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoSkill : MonoBehaviour
{
    public int SkillToDo;
    // Start is called before the first frame update
    void Start()
    {
        var tempChooseSkill = FindAnyObjectByType<Chouse>();
        if (tempChooseSkill != null)
        {
            SkillToDo = tempChooseSkill.GetSkillID();
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
