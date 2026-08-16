using UnityEngine;

public class OptionsManager : MonoBehaviour
{
    public GameObject optionsPanel; // 选项界面的 Panel

    // 打开选项界面
    public void OpenOptions()
    {
        if (optionsPanel != null)
        {
            optionsPanel.SetActive(true);
        }
    }

    // 关闭选项界面
    public void CloseOptions()
    {
        if (optionsPanel != null)
        {
            optionsPanel.SetActive(false);
        }
    }
}
