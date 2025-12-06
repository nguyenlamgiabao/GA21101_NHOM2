using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoinFly : MonoBehaviour
{
    public float flySpeed = 8f;
    public float delayBeforeFly;

    private bool startFly = false;
    private Transform targetUI;

    void Start()
    {
        targetUI = CoinUIManager.instance.coinUIPosition;
        Invoke(nameof(StartFly), delayBeforeFly);
    }

    void StartFly()
    {
        startFly = true;
    }

    void Update()
    {
        if (!startFly) return;

        Vector3 uiPos = targetUI.position;
        Vector3 worldUIPos = Camera.main.ScreenToWorldPoint(uiPos);
        worldUIPos.z = 0;

        transform.position = Vector3.Lerp(transform.position, worldUIPos, flySpeed * Time.deltaTime);

        if (Vector2.Distance(transform.position, worldUIPos) < 0.3f)
        {
            CoinUIManager.instance.NotifyCoinArrived();
            Destroy(gameObject);
        }
    }
}