using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Conecta la vida del jugador con el HUD y con la derrota.
/// Ponelo en el PlayerCapsule (junto a Health).
/// </summary>
[RequireComponent(typeof(Health))]
public class PlayerHealth : MonoBehaviour
{
    [Header("HUD (opcional)")]
    public Slider healthBar;
    public TextMeshProUGUI healthText;

    private Health health;

    void Awake()
    {
        health = GetComponent<Health>();
    }

    void OnEnable()
    {
        health.HealthChanged += OnHealthChanged;
        health.Died += OnDied;
    }

    void OnDisable()
    {
        health.HealthChanged -= OnHealthChanged;
        health.Died -= OnDied;
    }

    void Start()
    {
        OnHealthChanged(health.Current, health.Max);
    }

    private void OnHealthChanged(float current, float max)
    {
        if (healthBar != null)
        {
            healthBar.maxValue = max;
            healthBar.value = current;
        }

        if (healthText != null)
        {
            healthText.text = "Vida: " + Mathf.CeilToInt(current) + " / " + Mathf.CeilToInt(max);
        }
    }

    private void OnDied()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.LoseGame();
        }
    }
}
