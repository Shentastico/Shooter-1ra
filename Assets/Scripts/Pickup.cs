using UnityEngine;

/// <summary>
/// Objeto recolectable. Ponelo en un objeto con un Collider marcado como "Is Trigger".
/// Según los valores que cargues, es una caja de munición, un botiquín o una moneda.
/// </summary>
public class Pickup : MonoBehaviour
{
    [Header("Qué da al recogerlo")]
    public int ammoAmount = 0;
    public float healthAmount = 0f;
    public int coinValue = 0;
    public int scorePoints = 0;

    [Header("Aspecto")]
    public bool rotate = true;

    void Update()
    {
        if (rotate) transform.Rotate(0f, 90f * Time.deltaTime, 0f);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        if (ammoAmount > 0)
        {
            WeaponAmmo ammo = other.GetComponentInParent<WeaponAmmo>();
            if (ammo != null) ammo.AddAmmo(ammoAmount);
        }

        if (healthAmount > 0f)
        {
            Health health = other.GetComponentInParent<Health>();
            if (health != null) health.Heal(healthAmount);
        }

        if (GameManager.Instance != null)
        {
            if (coinValue > 0) GameManager.Instance.AddCoins(coinValue);
            if (scorePoints > 0) GameManager.Instance.AddScore(scorePoints);
        }

        Destroy(gameObject);
    }
}
