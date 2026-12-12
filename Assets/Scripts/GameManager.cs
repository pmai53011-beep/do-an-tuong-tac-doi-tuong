using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;               // MỚI: để dùng Slider


public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public TextMeshProUGUI scoreText;
    public Slider progressSlider;   // MỚI: kéo Slider trong Canvas vào đây
    public GameObject gameOverPanel;
    public GameObject winPanel;
    public int coinsToWin = 1;
    public string menuSceneName = "MenuScene";

    private int score;
    private bool isEnded;

    // Số điểm cần đạt để thắng (giữ đúng logic cũ của bạn)
    private int TargetScore => coinsToWin * 10;

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
    }

    void Start()
    {
        gameOverPanel.SetActive(false);
        if (winPanel != null) winPanel.SetActive(false);

        // MỚI: cài đặt thanh tiến trình
        if (progressSlider != null)
        {
            progressSlider.minValue = 0;
            progressSlider.maxValue = TargetScore;
            progressSlider.value = 0;
        }

        UpdateScoreUI();
    }

    public void AddScore(int amount)
    {
        if (isEnded) return;
        score += amount;
        UpdateScoreUI();
        if (score >= TargetScore) Win();
    }

    void UpdateScoreUI()
    {
        scoreText.text = "COINS: " + score + " / " + TargetScore;

        // MỚI: cập nhật thanh ngang mỗi khi ăn coin
        if (progressSlider != null)
            progressSlider.value = score;
    }

    public void GameOver()
    {
        if (isEnded) return;
        isEnded = true;
        gameOverPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    void Win()
    {
        isEnded = true;
        if (winPanel != null) winPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void LoadMenu()
    {
        SceneManager.LoadScene(menuSceneName);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}