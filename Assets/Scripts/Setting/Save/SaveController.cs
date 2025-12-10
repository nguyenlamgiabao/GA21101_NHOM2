using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SaveController : MonoBehaviour
{
    private string folderPath;
    private string savePath;

    private void Awake()
    {
        // Thư mục bạn muốn
        folderPath = @"E:\Unity\Unity Project\GA21101_NHOM2\Assets\Data\SaveData";

        // Nếu chưa có thư mục thì tạo
        if (!Directory.Exists(folderPath))
        {
            Directory.CreateDirectory(folderPath);
        }

        // File lưu trong thư mục đó
        savePath = Path.Combine(folderPath, "save.json");
    }

    public void SaveGame(Transform player)
    {
        PlayerSaveData data = new PlayerSaveData();

        // Lưu scene hiện tại
        data.sceneName = SceneManager.GetActiveScene().name;

        // Lưu vị trí người chơi
        data.posX = player.position.x;
        data.posY = player.position.y;
        data.posZ = player.position.z;

        // Convert sang JSON và ghi xuống file
        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(savePath, json);

        Debug.Log("Đã lưu game tại: " + savePath);
    }

    public PlayerSaveData LoadGame()
    {
        if (!File.Exists(savePath))
        {
            Debug.Log("Không tìm thấy file save!");
            return null;
        }

        string json = File.ReadAllText(savePath);
        return JsonUtility.FromJson<PlayerSaveData>(json);
    }
}
