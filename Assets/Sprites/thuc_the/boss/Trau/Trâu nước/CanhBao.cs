using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class CanhBao : MonoBehaviour
{
    public GameObject warningPrefab; // Prefab dấu !

    // Cho phép cảnh báo đi theo 1 transform (VD: boss)
    public IEnumerator ShowWarning(Transform target, Vector3 offset)
    {

        GameObject warning = Instantiate(warningPrefab, target.position + offset, Quaternion.identity);
        Destroy(warning, 2f);

        // Trong thời gian 1 giây, cho nó bám theo vị trí boss
        float duration = 1f;
        float timer = 0f;

        while (timer < duration)
        {
            if (target != null)
                warning.transform.position = target.position + offset;

            timer += Time.deltaTime;
            yield return null;
        }

        Destroy(warning);
    }
}
