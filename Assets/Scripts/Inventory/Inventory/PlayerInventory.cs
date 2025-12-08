using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    public static PlayerInventory instance;

    public string currentWeaponID;

    private void Awake()
    {
        instance = this;
    }

    public void PickupWeapon(string weaponID)
    {
        currentWeaponID = weaponID;
        Debug.Log("Đã nhặt vũ khí: " + weaponID);

        // TODO: Gắn weapon prefab vào Player
        // TODO: Update UI
    }
}
