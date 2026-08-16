using UnityEngine;
using UnityEngine.SceneManagement;

public class DeathPanelManage : MonoBehaviour
{
    public GameObject DeathPanel; // 选项界面的 Panel

    // 打开选项界面
    public void OpenOptions()
    {
        if (DeathPanel != null)
        {
            DeathPanel.SetActive(true);
        }
    }

    // 跳转到游戏场景
    public void Restart()
    {
        SceneManager.LoadScene("GameScene"); // 确保游戏场景名称正确
    }


    // 退出游戏
    public void QuitGame()
    {
        Application.Quit();

        // 在编辑器中测试时，可以使用下面这行代码
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
