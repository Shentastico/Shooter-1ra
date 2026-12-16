using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

/// <summary>
/// Menú de inicio. Va en un objeto vacío de la escena "MainMenu".
/// Los botones llaman a Play(), Quit() y ResetSavedData() desde su evento OnClick.
/// </summary>
public class MenuManager : MonoBehaviour
{
    public string gameSceneName = "Playground";
    public TextMeshProUGUI statsText;   // opcional: muestra los datos guardados

    void Start()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        RefreshStats();
    }

    public void Play()
    {
        SceneManager.LoadScene(gameSceneName);
    }

    public void Quit()
    {
        Application.Quit();
    }

    /// <summary>Borra los datos guardados (récord, kills y monedas totales).</summary>
    public void ResetSavedData()
    {
        PlayerPrefs.DeleteKey(GameManager.KeyHighScore);
        PlayerPrefs.DeleteKey(GameManager.KeyTotalKills);
        PlayerPrefs.DeleteKey(GameManager.KeyTotalCoins);
        PlayerPrefs.Save();

        RefreshStats();
    }

    private void RefreshStats()
    {
        if (statsText == null) return;

        statsText.text = "Récord: " + PlayerPrefs.GetInt(GameManager.KeyHighScore, 0)
                       + "\nEliminados en total: " + PlayerPrefs.GetInt(GameManager.KeyTotalKills, 0)
                       + "\nMonedas en total: " + PlayerPrefs.GetInt(GameManager.KeyTotalCoins, 0);
    }
}
