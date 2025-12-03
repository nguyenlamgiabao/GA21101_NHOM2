using System.Collections.Generic;
using System.IO;
using Cinemachine;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SaveController : MonoBehaviour
{
    private string saveLocation;
    private InventoryController inventoryController;

    private static SaveController instance;

    void Awake()
    {
        // Singleton để không tạo thêm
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
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void Start()
    {
        string folderPath = @"E:\Unity\Unity Project\GA21101_NHOM2\Assets\Data\SaveData";

        if (!Directory.Exists(folderPath))
            Directory.CreateDirectory(folderPath);

        saveLocation = Path.Combine(folderPath, "saveData.json");

        Debug.Log("Save Path: " + saveLocation);

        LoadGame(); // load lần đầu
    }

    // Gọi khi scene mới load xong
    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Debug.Log("Đã load scene: " + scene.name);

        // Lấy lại InventoryController của scene mới
        inventoryController = FindObjectOfType<InventoryController>();

        LoadGame(); // load lại dữ liệu
    }

    public void SaveGame()
    {
        SaveData saveData = new SaveData
        {
            playerPosition = GameObject.FindGameObjectWithTag("Player").transform.position,
            sceneName = SceneManager.GetActiveScene().name,
            inventorySaveData = inventoryController.GetInventoryItems()
        };

        File.WriteAllText(saveLocation, JsonUtility.ToJson(saveData));
        Debug.Log("Đã save game");
    }

    public void LoadGame()
    {
        if (!File.Exists(saveLocation))
        {
            SaveGame();
            return;
        }

        string json = File.ReadAllText(saveLocation);
        SaveData saveData = JsonUtility.FromJson<SaveData>(json);

        // Khôi phục vị trí player
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
            player.transform.position = saveData.playerPosition;

        // Load inventory
        if (inventoryController == null)
            inventoryController = FindObjectOfType<InventoryController>();

        inventoryController.SetInventoryItems(saveData.inventorySaveData);

        Debug.Log("Đã load dữ liệu game");
    }
}
