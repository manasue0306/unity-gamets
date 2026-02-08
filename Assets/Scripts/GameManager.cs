using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("UI要素")]
    [SerializeField] private Text scoreText;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private Text finalScoreText;

    private int score = 0;
    private bool gameActive = true;

    void Awake()
    {
        // シングルトンパターン
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        score = 0;
        gameActive = true;
        UpdateScoreUI();
        
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);
    }

    public void AddScore(int points)
    {
        if (!gameActive)
            return;

        score += points;
        UpdateScoreUI();
    }

    public void GameOver()
    {
        if (!gameActive)
            return;

        gameActive = false;
        
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
            if (finalScoreText != null)
                finalScoreText.text = "最終スコア: " + score;
        }
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public bool IsGameActive()
    {
        return gameActive;
    }

    private void UpdateScoreUI()
    {
        if (scoreText != null)
            scoreText.text = "スコア: " + score;
    }
}
