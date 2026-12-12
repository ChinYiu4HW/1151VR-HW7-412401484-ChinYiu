using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameDirector : MonoBehaviour
{
    [Header("遊戲中 UI（Legacy Text）")]
    public Text moneyText;
    public Text timerText;

    [Header("結束畫面 UI")]
    public GameObject gameOverPanel;     // 倒數結束時跳出UI
    public Text finalMoneyText;          

    [Header("遊戲設定")]
    public float totalTime = 60.0f;
    public bool isGameOver = false;

    private int money = 0;
    private float delta = 0f;
    private float remainTime;

    void Start()
    {
        Time.timeScale = 1f;
        remainTime = totalTime;
        isGameOver = false;

        if (moneyText == null)
        {
            GameObject mObj = GameObject.Find("MoneyText");
            if (mObj != null) moneyText = mObj.GetComponent<Text>();
        }

        if (timerText == null)
        {
            GameObject tObj = GameObject.Find("TimerText");
            if (tObj != null) timerText = tObj.GetComponent<Text>();
        }

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false); // 遊戲開始時先隱藏 UI
        }

        RefreshUI();
    }

    void Update()
    {
        if (isGameOver) return;

        delta += Time.deltaTime;
        if (delta >= 0.1f)
        {
            remainTime -= delta;
            delta = 0f;

            if (remainTime <= 0f)
            {
                remainTime = 0f;
                EndGame();
            }

            RefreshUI();
        }
    }

    public void AddMoney(int amount)
    {
        if (isGameOver) return;
        money += amount;
        RefreshUI();
    }

    void EndGame()
    {
        isGameOver = true;
        Time.timeScale = 0f; // 停止遊戲時間

        if (finalMoneyText != null)
        {
            finalMoneyText.text = "最終獲得金額: " + money + " 元";
        }

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true); // 跳出結束畫面 UI
        }
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void RefreshUI()
    {
        if (moneyText != null)
        {
            moneyText.text = "Money: " + money;
        }

        if (timerText != null)
        {
            timerText.text = "Timer: " + Mathf.CeilToInt(remainTime);
        }
    }
}