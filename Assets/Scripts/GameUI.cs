using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameUI : MonoBehaviour
{
    // ===== ของบนจอ =====
    [SerializeField] private Health playerHealth;
    [SerializeField] private Image hpFill;
    [SerializeField] private Text scoreText;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private Text finalScoreText;

    private int score;

    // ===== สมัครฟัง Event =====
    private void OnEnable()
    {
        playerHealth.OnHealthChanged += UpdateHp;
        playerHealth.OnDied += ShowGameOver;
        Enemy.OnAnyEnemyKilled += AddScore;
    }

    // ===== เลิกฟัง Event =====
    private void OnDisable()
    {
        playerHealth.OnHealthChanged -= UpdateHp;
        playerHealth.OnDied -= ShowGameOver;
        Enemy.OnAnyEnemyKilled -= AddScore;
    }

    // ===== เริ่มเกม =====
    private void Start()
    {
        Time.timeScale = 1f;
        gameOverPanel.SetActive(false);
        UpdateHp(playerHealth.CurrentHp, playerHealth.MaxHp);
        AddScore(0);
    }

    // ===== ปุ่มเล่นใหม่ / ออก =====
    private void Update()
    {
        if (gameOverPanel.activeSelf && Input.GetKeyDown(KeyCode.R))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Application.Quit();
        }
    }

    // ===== ตอบสนอง Event =====
    private void UpdateHp(int current, int max)
    {
        hpFill.fillAmount = (float)current / max;
    }

    private void AddScore(int amount)
    {
        score += amount;
        scoreText.text = "SCORE: " + score;
    }

    private void ShowGameOver()
    {
        gameOverPanel.SetActive(true);
        finalScoreText.text = "SCORE: " + score;
        Time.timeScale = 0f;
    }
}
