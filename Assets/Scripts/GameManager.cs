using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

/// <summary>
/// Controla el estado de la partida: puntaje, kills, monedas, victoria/derrota
/// y el guardado con PlayerPrefs.
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    // Claves de PlayerPrefs (públicas para que el menú las pueda leer)
    public const string KeyHighScore = "HighScore";
    public const string KeyTotalKills = "TotalKills";
    public const string KeyTotalCoins = "TotalCoins";

    [Header("Reglas")]
    public int totalEnemiesToWin = 5;   // lo pisa el WaveManager

    [Header("HUD")]
    public TextMeshProUGUI killCounterText;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI coinsText;
    public TextMeshProUGUI highScoreText;

    [Header("Paneles")]
    public GameObject victoryPanel;
    public GameObject gameOverPanel;
    public TextMeshProUGUI victoryStatsText;    // opcional
    public TextMeshProUGUI gameOverStatsText;   // opcional

    [Header("Escenas")]
    public string menuSceneName = "MainMenu";

    public int EnemiesDefeated { get; private set; }
    public int Score { get; private set; }
    public int Coins { get; private set; }

    private bool gameEnded = false;

    void Awake()
    {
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
        Time.timeScale = 1f; // por si se recargó la escena estando en pausa

        // Al empezar (o reintentar) el cursor vuelve a quedar bloqueado para apuntar
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (victoryPanel != null) victoryPanel.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);

        UpdateUI();
    }

    // ---------- Reglas de la partida ----------

    public void SetTotalEnemies(int total)
    {
        totalEnemiesToWin = total;
        UpdateUI();
    }

    public void EnemyDefeated()
    {
        if (gameEnded) return;

        EnemiesDefeated++;
        UpdateUI();

        if (EnemiesDefeated >= totalEnemiesToWin)
        {
            WinGame();
        }
    }

    public void AddScore(int points)
    {
        if (gameEnded) return;
        Score += points;
        UpdateUI();
    }

    public void AddCoins(int amount)
    {
        if (gameEnded) return;
        Coins += amount;
        UpdateUI();
    }

    // ---------- UI ----------

    void UpdateUI()
    {
        if (killCounterText != null)
            killCounterText.text = "Eliminados: " + EnemiesDefeated + " / " + totalEnemiesToWin;

        if (scoreText != null)
            scoreText.text = "Puntos: " + Score;

        if (coinsText != null)
            coinsText.text = "Monedas: " + Coins;

        if (highScoreText != null)
            highScoreText.text = "Récord: " + PlayerPrefs.GetInt(KeyHighScore, 0);
    }

    // ---------- Fin de la partida ----------

    void WinGame()
    {
        EndGame(victoryPanel, victoryStatsText);
    }

    public void LoseGame()
    {
        if (gameEnded) return;
        EndGame(gameOverPanel, gameOverStatsText);
    }

    private void EndGame(GameObject panel, TextMeshProUGUI statsText)
    {
        gameEnded = true;

        int highScore = SaveProgress();

        if (statsText != null)
        {
            statsText.text = "Puntos: " + Score
                           + "\nMejor puntaje: " + highScore
                           + "\nEliminados: " + EnemiesDefeated
                           + "\nMonedas: " + Coins;
        }

        if (panel != null) panel.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 0f;
    }

    /// <summary>Guarda con PlayerPrefs y devuelve el mejor puntaje.</summary>
    private int SaveProgress()
    {
        int highScore = PlayerPrefs.GetInt(KeyHighScore, 0);
        if (Score > highScore)
        {
            highScore = Score;
            PlayerPrefs.SetInt(KeyHighScore, highScore);
        }

        PlayerPrefs.SetInt(KeyTotalKills, PlayerPrefs.GetInt(KeyTotalKills, 0) + EnemiesDefeated);
        PlayerPrefs.SetInt(KeyTotalCoins, PlayerPrefs.GetInt(KeyTotalCoins, 0) + Coins);
        PlayerPrefs.Save();

        return highScore;
    }

    // ---------- Botones de los paneles ----------

    public void RestartGame()
    {
        Time.timeScale = 1f; // restaurar el tiempo antes de recargar
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void GoToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(menuSceneName);
    }
}
