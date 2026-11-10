using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerDamageReceiver : MonoBehaviour
{
    [Header("UI")]
    public GameObject gameOverPanel;

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.gameObject.CompareTag("Enemy"))
        {
            Debug.Log("¡El enemigo derrotó al jugador!");

            if (gameOverPanel != null)
            {
                gameOverPanel.SetActive(true);
            }

            // Liberar y mostrar el cursor para poder hacer clic
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            // Pausar el juego
            Time.timeScale = 0f;
        }
    }

    public void RestartGame()
    {
        Time.timeScale = 1f; // Restaurar el tiempo antes de recargar
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}