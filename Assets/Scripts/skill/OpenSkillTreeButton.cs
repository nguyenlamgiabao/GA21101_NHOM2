using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OpenSkillTreeButton : MonoBehaviour
{
    private void Update()
    {
        Open_Exit_WithKey();
    }
    int state = 0;
    public GameObject SkillUI;
    public void Open_Exit_SkillTree()
    {
        if (SkillUI == null) return;
        if (state == 0)
        {
            state = 1;
            SkillUI.SetActive(true);
        }
        else
        {
            SkillUI.SetActive(false);
            state = 0;
        }
    }
    public void Open_Exit_WithKey()
    {
        if (SkillUI == null) return;
        if (state == 0 && Input.GetKeyDown(KeyCode.K))
        {
            state = 1;
            SkillUI.SetActive(true);
        }
        else if (state == 1 && Input.GetKeyDown(KeyCode.K))
        {
            SkillUI.SetActive(false);
            state = 0;
        }
    }
}
