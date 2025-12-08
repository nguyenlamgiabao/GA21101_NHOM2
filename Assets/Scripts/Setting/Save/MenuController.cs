using UnityEngine;
using UnityEngine.UI;

public class MenuController : MonoBehaviour
{
    public Button continueButton;
    public SaveController saveController;

    private void Start()
    {
        UpdateContinueButton();
    }

    // Kiểm tra dữ liệu save để ẩn/hiện nút Continue
    public void UpdateContinueButton()
    {
        if (saveController == null)
        {
            Debug.LogWarning("SaveController chưa gán!");
            continueButton.gameObject.SetActive(false);
            return;
        }

        // if (System.IO.File.Exists(saveController.GetSavePath()))
        // {
        //     continueButton.gameObject.SetActive(true);
        // }
        // else
        // {
        //     continueButton.gameObject.SetActive(false);
        // }
    }
}
