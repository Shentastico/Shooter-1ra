using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using TMPro;

/// <summary>
/// Genera las oleadas de enemigos con una corrutina.
/// Usa arreglos para los prefabs de enemigo, los puntos de aparición y los enemigos por oleada.
/// </summary>
public class WaveManager : MonoBehaviour
{
    [Header("Enemigos y puntos de aparición")]
    public GameObject[] enemyPrefabs;     // arrastrá acá los tipos de enemigo
    public Transform[] spawnPoints;       // objetos vacíos repartidos por el mapa

    [Header("Oleadas")]
    public int[] enemiesPerWave = { 3, 5, 7 };
    public float timeBetweenWaves = 4f;
    public float spawnInterval = 1f;

    [Header("HUD (opcional)")]
    public TextMeshProUGUI waveText;

    void Start()
    {
        // La victoria llega al eliminar todos los enemigos de todas las oleadas
        int total = 0;
        foreach (int n in enemiesPerWave) total += n;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.SetTotalEnemies(total);
        }

        StartCoroutine(RunWaves());
    }

    private IEnumerator RunWaves()
    {
        int spawnedSoFar = 0;

        for (int wave = 0; wave < enemiesPerWave.Length; wave++)
        {
            ShowText("Oleada " + (wave + 1) + " / " + enemiesPerWave.Length + " - ¡Preparate!");
            yield return new WaitForSeconds(timeBetweenWaves);

            ShowText("Oleada " + (wave + 1) + " / " + enemiesPerWave.Length);

            for (int i = 0; i < enemiesPerWave[wave]; i++)
            {
                if (SpawnEnemy()) spawnedSoFar++;
                yield return new WaitForSeconds(spawnInterval);
            }

            // Esperar a que el jugador elimine toda la oleada antes de seguir
            yield return new WaitUntil(() =>
                GameManager.Instance == null || GameManager.Instance.EnemiesDefeated >= spawnedSoFar);
        }
    }

    private bool SpawnEnemy()
    {
        if (enemyPrefabs.Length == 0 || spawnPoints.Length == 0)
        {
            Debug.LogWarning("WaveManager: faltan prefabs de enemigo o puntos de aparición.");
            return false;
        }

        GameObject prefab = enemyPrefabs[Random.Range(0, enemyPrefabs.Length)];
        Transform point = spawnPoints[Random.Range(0, spawnPoints.Length)];

        // Ajustar la posición al NavMesh para que el enemigo pueda caminar
        Vector3 position = point.position;
        if (NavMesh.SamplePosition(point.position, out NavMeshHit hit, 3f, NavMesh.AllAreas))
        {
            position = hit.position;
        }

        Instantiate(prefab, position, point.rotation);
        return true;
    }

    private void ShowText(string message)
    {
        if (waveText != null) waveText.text = message;
    }
}
