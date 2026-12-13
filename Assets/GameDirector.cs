using UnityEngine;
using UnityEngine.UI;

public class GameDirector : MonoBehaviour
{
    public static GameDirector Instance; // 讓金幣方便呼叫導演
    public Text moneyText;
    public Text timerText;
    public float timer = 60f;
    public int money = 0;
    public bool isGameOver = false;

    void Awake() { Instance = this; }

    void Update()
    {
        if (isGameOver) return;

        timer -= Time.deltaTime;
        if (timer <= 0)
        {
            timer = 0;
            isGameOver = true;
            Time.timeScale = 0; // 時間到停止遊戲
        }
        timerText.text = "Time: " + Mathf.CeilToInt(timer);
    }

    public void AddMoney(int amount)
    {
        if (isGameOver) return;
        money += amount;
        moneyText.text = "Money: " + money;
    }
}