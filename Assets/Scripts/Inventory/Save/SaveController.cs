using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SaveController : MonoBehaviour
{
    private string saveLocation;
    private InventoryController inventoryController;

    private static SaveController instance;
    public static SaveController Instance { get { return instance; } }

    private SaveData loadedData; // lưu dữ liệu load trước

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(this.gameObject);
        }
        else
        {
            Destroy(this.gameObject);
            return;
        }

        string folderPath = @"E:\Unity\Unity Project\GA21101_NHOM2\Assets\Data\SaveData";
        if (!Directory.Exists(folderPath)) Directory.CreateDirectory(folderPath);
        saveLocation = Path.Combine(folderPath, "saveData.json");

        // đọc JSON trước
        if (File.Exists(saveLocation))
        {
            string json = File.ReadAllText(saveLocation);
            loadedData = JsonUtility.FromJson<SaveData>(json);

            // load scene lưu trong JSON
            if (!string.IsNullOrEmpty(loadedData.sceneName))
            {
                if (SceneManager.GetActiveScene().name != loadedData.sceneName)
                {
                    SceneManager.LoadScene(loadedData.sceneName);
                }
            }
        }
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // InventoryController UI đã sẵn sàng
        inventoryController = FindObjectOfType<InventoryController>();

        // áp dụng dữ liệu player + inventory
        if (loadedData != null)
        {
            StartCoroutine(ApplyLoadedData());
        }
    }

    private IEnumerator ApplyLoadedData()
    {
        yield return null; // chờ frame để inventory UI spawn xong

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
            player.transform.position = loadedData.playerPosition;

        if (inventoryController != null && loadedData.inventorySaveData != null)
        {
            inventoryController.SetInventoryItems(loadedData.inventorySaveData);
        }
    }

    public void SaveGame()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        List<InventorySaveData> invData = inventoryController != null ? inventoryController.GetInventoryItems() : new List<InventorySaveData>();

        SaveData saveData = new SaveData
        {
            playerPosition = player != null ? player.transform.position : Vector3.zero,
            sceneName = SceneManager.GetActiveScene().name,
            inventorySaveData = invData
        };

        File.WriteAllText(saveLocation, JsonUtility.ToJson(saveData, true));
        Debug.Log("Đã save game");
    }
}
