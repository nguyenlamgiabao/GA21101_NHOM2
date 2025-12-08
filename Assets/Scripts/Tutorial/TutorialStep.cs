using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class TutorialStep
{
    public Sprite icon;     // icon trái
    public Sprite icon1;    // icon phải
    public string text;
    public KeyCode keyToPress;
    public KeyCode keyToPress1;

    [HideInInspector] public bool pressedKey1;
    [HideInInspector] public bool pressedKey2;

    public bool mustEnterZone;   // phải vào vùng để mở khóa step tiếp theo

}
