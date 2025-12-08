using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayGame : MonoBehaviour
{
    public string SceneName;
    private SceneManager sceneManager;

    // Lưu ý:
    // Gán Player (transform) vào script PlayGame trong Inspector
    // Gán SaveController vào script PlayGame trong Inspector
    // SaveController phải nằm trong scene để hoạt động
    // public Transform player;
    // public SaveController saveController;

    // public void PlayTheGame()
    // {
    //     SceneManager.LoadScene(SceneName);
    // }

    public void SceneMenu()
    {
        SceneManager.LoadScene("Menu");
        Time.timeScale = 1f;
    }

    // public void SaveGame()
    // {
    //     if (saveController == null || player == null)
    //     {
    //         Debug.LogError("SaveController hoặc Player chưa được gán trong Inspector!");
    //         return;
    //     }

    //     // Lưu game
    //     saveController.SaveGame(player);

    //     // Cập nhật nút Continue nếu đang ở Menu
    //     MenuController menu = FindObjectOfType<MenuController>();
    //     if (menu != null)
    //     {
    //         menu.UpdateContinueButton();
    //     }
    // }

    // public void ContinueGame()
    // {
    //     if (saveController == null)
    //     {
    //         Debug.LogError("SaveController chưa gán!");
    //         return;
    //     }

    //     FullSaveData data = saveController.LoadGame();
    //     if (data == null)
    //     {
    //         Debug.LogWarning("Không có dữ liệu để tiếp tục!");
    //         return;
    //     }

    //     // Load scene
    //     SceneManager.LoadScene(data.playerData.sceneName);

    //     // Coroutine để đặt player và stats sau khi scene load xong
    //     StartCoroutine(ApplySaveDataNextFrame(data));
    // }

    // private IEnumerator ApplySaveDataNextFrame(FullSaveData data)
    // {
    //     yield return null; // chờ frame kế tiếp (scene load xong)

    //     if (player != null)
    //     {
    //         // Vị trí player
    //         player.position = new Vector3(data.playerData.posX, data.playerData.posY, data.playerData.posZ);

    //         // Stats player
    //         PlayerStatsData.instance.health = data.statsData.health;
    //         PlayerStatsData.instance.armor = data.statsData.armor;
    //         PlayerStatsData.instance.weaponDamage = data.statsData.weaponDamage;
    //         PlayerStatsData.instance.isNewGame = data.statsData.isNewGame;

    //         // Nếu PlayerStatsData có method Save() hoặc Init(), gọi nếu cần
    //         PlayerStatsData.instance.Save();
    //     }
    //     else
    //     {
    //         Debug.LogError("Player chưa được gán!");
    //     }
    // }

    public void NewGame()
    {
        // // Ẩn nút Continue trước khi NewGame
        // MenuController menu = FindObjectOfType<MenuController>();
        // if (menu != null)
        // {
        //     menu.continueButton.gameObject.SetActive(false);
        // }

        // // Xoá file cũ nếu có
        // if (saveController != null)
        // {
        //     string path = saveController.GetSavePath();
        //     if (System.IO.File.Exists(path))
        //         System.IO.File.Delete(path);
        // }

        // Reset stats và load scene
        PlayerStatsData.instance.health = 2000;
        PlayerStatsData.instance.isNewGame = true;
        PlayerStatsData.instance.Save();

        SceneManager.LoadScene("SceneMoDau");

    }


    public void QuitGame()
    {
        Application.Quit();
    }
}
