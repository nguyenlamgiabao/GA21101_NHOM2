using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerGhost : MonoBehaviour
{
    public GameObject ghostPrefab;
    bool wantGhost = false;

    public void RequestGhost() // animation event gọi
    {
        wantGhost = true;
    }

    void LateUpdate()
    {
        if (wantGhost)
        {
            SpawnGhost();
            wantGhost = false;
        }
    }

    void SpawnGhost()
    {
        GameObject g = Instantiate(ghostPrefab, transform.position, transform.rotation);
        SpriteRenderer srGhost = g.GetComponent<SpriteRenderer>();
        SpriteRenderer srPlayer = GetComponent<SpriteRenderer>();
        srGhost.sprite = srPlayer.sprite; // lúc này sprite đã update đúng frame
        srGhost.flipX = srPlayer.flipX;
        g.transform.localScale = transform.localScale;
        srGhost.color = new Color(1f, 1f, 1f, 0.8f);
    }

}
