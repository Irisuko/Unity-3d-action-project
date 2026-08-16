using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManage : MonoBehaviour
{
    public OptionsManager optionsManager; // 引用 OptionsManager 脚本
    // 跳转到游戏场景
    public void PlayGame()
    {
        SceneManager.LoadScene("GameScene"); // 确保游戏场景名称正确
    }

    // 打开选项菜单（如果有）
    public void OpenOptions()
    {
        if (optionsManager != null)
        {
            optionsManager.OpenOptions(); // 调用 OptionsManager 的方法
        }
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
