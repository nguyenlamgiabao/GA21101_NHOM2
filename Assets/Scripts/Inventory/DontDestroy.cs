using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DontDestroy : MonoBehaviour
{
    private static GameObject[] persistentObjects = new GameObject[6];
    public int objectIndex;

    void Start()
    {
        if (persistentObjects[objectIndex] == null)
        {
            persistentObjects[objectIndex] = this.gameObject;
            DontDestroyOnLoad(this.gameObject);
        }
        else if (persistentObjects[objectIndex] != this.gameObject)
        {
            Destroy(this.gameObject);
        }
    }
}
