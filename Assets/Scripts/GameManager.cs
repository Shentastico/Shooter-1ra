using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public int totalEnemiesToWin = 5;
    private int enemiesDefeated = 0;

    public TextMeshProUGUI killCounterText;
    public GameObject victoryPanel; // Referencia al panel de victoria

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
        UpdateUI();
        if (victoryPanel != null)
        {
            victoryPanel.SetActive(false); // Asegurar que inicia oculto
        }
    }

    public void EnemyDefeated()
    {
        enemiesDefeated++;
        UpdateUI();

        if (enemiesDefeated >= totalEnemiesToWin)
        {
            WinGame();
        }
    }

    void UpdateUI()
    {
        if (killCounterText != null)
        {
            killCounterText.text = "Eliminados: " + enemiesDefeated + " / " + totalEnemiesToWin;
        }
    }

    void WinGame()
    {
        if (victoryPanel != null)
        {
            victoryPanel.SetActive(true);
        }
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 0f;
    }

    // Método opcional para reiniciar desde un botón
    public void RestartGame()
    {
        Time.timeScale = 1f; // Restaura el tiempo antes de recargar
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}