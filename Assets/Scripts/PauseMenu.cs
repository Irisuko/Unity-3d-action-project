using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    public GameObject pauseMenuUI; // 引用暂停菜单的 UI Panel
    public MonoBehaviour CameraController; // 引用摄像头旋转脚本
    private bool isPaused = false;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
            {
                Resume();
            }
            else
            {
                Pause();
            }
        }
    }

    public void Resume()
    {
        pauseMenuUI.SetActive(false);
        Time.timeScale = 1f; // 恢复游戏时间
        if (CameraController != null)
        {
            CameraController.enabled = true; // 启用摄像头旋转脚本
        }
        isPaused = false;
    }

    void Pause()
    {
        pauseMenuUI.SetActive(true);
        Time.timeScale = 0f; // 暂停游戏时间
        if (CameraController != null)
        {
            CameraController.enabled = false; // 禁用摄像头旋转脚本
        }
        isPaused = true;
    }

    public void LoadMainMenu()
    {
        Time.timeScale = 1f; // 恢复游戏时间
        SceneManager.LoadScene("Mainmenu"); // 与 Build Settings 中的场景名称保持一致
    }
}
