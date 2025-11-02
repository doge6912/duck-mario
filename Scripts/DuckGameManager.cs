using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class DuckGameManager : MonoBehaviour
{
    public static DuckGameManager Instance;

    [Header("Player")]
    public DuckMovement player;
    public Transform spawnPoint;

    [Header("UI")]
    public Text scoreText, livesText, levelText, healthText, powerupText;
    public GameObject gameOverPanel, winPanel;

    [Header("Game Rules")]
    public int startingLives = 5;
    public int coinsForLife = 100;
    public int totalLevels = 10;

    private int score, lives, coins, currentLevel = 1;
    private bool shieldActive;

    private void Awake()
    {
        // Singleton
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        // Find player if not assigned
        if (player == null)
            player = FindObjectOfType<DuckMovement>();

        if (player == null)
        {
            Debug.LogError("[DuckGameManager] Player (DuckMovement) not found in scene!");
            enabled = false;
            return;
        }
    }

    private void Start()
    {
        // Safe spawn point setup
        if (spawnPoint == null)
        {
            if (player != null)
                spawnPoint = player.transform;
            else
            {
                Debug.LogWarning("[DuckGameManager] No spawn point and no player. Using origin.");
                spawnPoint = new GameObject("SpawnPoint").transform;
                spawnPoint.position = Vector3.zero;
            }
        }

        lives = startingLives;
        UpdateUI();
        UpdateHealthUI(player.maxHealth);
    }

    public void AddScore(int points)
    {
        score += points;
        coins += points;
        if (coins >= coinsForLife)
        {
            coins -= coinsForLife;
            lives++;
            if (powerupText) powerupText.text = "EXTRA LIFE!";
            Invoke(nameof(ClearPowerupText), 1f);
        }
        UpdateUI();
    }

    public void AddCoins(int c)
    {
        coins += c;
        if (coins >= coinsForLife)
        {
            coins -= coinsForLife;
            lives++;
            if (powerupText) powerupText.text = "EXTRA LIFE!";
            Invoke(nameof(ClearPowerupText), 1f);
        }
        UpdateUI();
    }

    public void LoseLife()
    {
        lives--;
        UpdateUI();
        if (lives <= 0)
            GameOver();
        else
            RespawnPlayer();
    }

    public void TakeDamage(int dmg)
    {
        if (shieldActive)
        {
            DeactivateShield();
            return;
        }
        player?.TakeDamage(dmg);
    }

    public void ActivateShield()
    {
        shieldActive = true;
        if (powerupText) powerupText.text = "SHIELD!";
        StartCoroutine(ShieldTimer());
    }

    private IEnumerator ShieldTimer()
    {
        yield return new WaitForSeconds(5f);
        DeactivateShield();
    }

    public void DeactivateShield()
    {
        shieldActive = false;
        if (powerupText) powerupText.text = "";
    }

    public void CollectHealth(int amt)
    {
        player?.Heal(amt);
    }

    public void CollectSpeedBoost()
    {
        StartCoroutine(SpeedBoost());
    }

    public void CollectJumpBoost()
    {
        StartCoroutine(JumpBoost());
    }

    private IEnumerator SpeedBoost()
    {
        float old = player.moveSpeed;
        player.moveSpeed *= 1.5f;
        if (powerupText) powerupText.text = "SPEED!";
        yield return new WaitForSeconds(5f);
        player.moveSpeed = old;
        if (powerupText) powerupText.text = "";
    }

    private IEnumerator JumpBoost()
    {
        float old = player.jumpVelocity;
        player.jumpVelocity *= 1.4f;
        if (powerupText) powerupText.text = "JUMP!";
        yield return new WaitForSeconds(5f);
        player.jumpVelocity = old;
        if (powerupText) powerupText.text = "";
    }

    public void UpdateHealthUI(int hp)
    {
        if (healthText)
            healthText.text = $"HP: {hp}";
    }

    private void UpdateUI()
    {
        if (scoreText) scoreText.text = $"Score: {score}";
        if (livesText) livesText.text = $"Lives: {lives}";
        if (levelText) levelText.text = $"Level: {currentLevel}";
    }

    private void ClearPowerupText()
    {
        if (powerupText) powerupText.text = "";
    }

    public void CompleteLevel()
    {
        currentLevel++;
        UpdateUI();
        if (currentLevel > totalLevels)
            WinGame();
        else
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void RespawnPlayer()
    {
        if (player != null && spawnPoint != null)
        {
            player.transform.position = spawnPoint.position;
            player.GetComponent<DuckMovement>().Heal(100); // full heal on respawn
        }
    }

    private void GameOver()
    {
        if (gameOverPanel) gameOverPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    private void WinGame()
    {
        if (winPanel) winPanel.SetActive(true);
        Time.timeScale = 0f;

        int highScore = PlayerPrefs.GetInt("HighScore", 0);
        if (score > highScore)
        {
            PlayerPrefs.SetInt("HighScore", score);
            PlayerPrefs.Save();
        }
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
    }
}