using System.Collections;
using System.Collections.Generic;
using System.Xml.Serialization;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UIGame : MonoBehaviour
{
    public static UIGame st;
    public GameObject deathPanel; // 选项界面的 Panel
    public GameObject winPanel; // 选项界面的 Panel
    private int curScore=0;
    public int targetScore;
    private bool hasWon=false;
    public TMP_Text scoreText;

    public float gameTime;
    public TMP_Text gameTimeText1;
    public TMP_Text gameTimeText2;
    void Awake()
    {
        st = this;
    }
    void Start()
    {
        Time.timeScale = 1f;
        NPCController[] enemies = GameObject.FindObjectsOfType<NPCController>();
        foreach (NPCController enemy in enemies)
        {
            enemy.OnDie += ()=> AddCore(10);
        }
        FindObjectOfType<PlayerMove>().OnDie += OnDeath;

        BossController[] bosses = GameObject.FindObjectsOfType<BossController>();
        foreach (BossController boss in bosses)
        {
            boss.OnDie += () => AddCore(10);
        }
    }
    void Update()
    {
        gameTime += Time.deltaTime;
    }
    //
    public void AddCore(int addScore = 10)
    {
        if (hasWon)
            return;

        curScore += addScore;
        scoreText.text = curScore.ToString();

        if(curScore>= targetScore)
        {
            hasWon = true;
            Time.timeScale = 0f;
            WinGame();
        }
    }
    public void OnDeath()
    {
        Time.timeScale = 0f;
        deathPanel.SetActive(true);
        int minutes = Mathf.FloorToInt(gameTime / 60);
        int seconds = Mathf.FloorToInt(gameTime % 60);
        gameTimeText1.text = string.Format("{0:00}:{1:00}", minutes, seconds);
        gameTimeText2.text = string.Format("{0:00}:{1:00}", minutes,seconds);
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

    public void WinGame()
    {
        winPanel.SetActive(true);
        Time.timeScale = 0f;

        int minutes = Mathf.FloorToInt(gameTime / 60);
        int seconds = Mathf.FloorToInt(gameTime % 60);
        gameTimeText1.text = string.Format("{0:00}:{1:00}", minutes, seconds);
        gameTimeText2.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }
}
