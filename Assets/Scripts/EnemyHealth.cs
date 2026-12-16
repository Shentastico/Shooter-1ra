using UnityEngine;

/// <summary>
/// Recibe los proyectiles, resta vida y, al morir, suma puntos, avisa al GameManager
/// y puede soltar un objeto (drop). Ponelo en el prefab del enemigo (junto a Health y EnemyAI).
/// </summary>
[RequireComponent(typeof(Health))]
public class EnemyHealth : MonoBehaviour
{
    [Header("Combate")]
    public float projectileDamage = 25f;
    public float destroyDelay = 3f;   // tiempo para que se vea la animación de muerte

    [Header("Recompensas")]
    public int scoreValue = 100;
    public GameObject[] dropPrefabs;                  // arreglo de posibles drops
    [Range(0f, 1f)] public float dropChance = 0.5f;   // probabilidad de soltar algo

    private Health health;
    private EnemyAI ai;

    void Awake()
    {
        health = GetComponent<Health>();
        ai = GetComponent<EnemyAI>();
    }

    void OnEnable()  { health.Died += OnDied; }
    void OnDisable() { health.Died -= OnDied; }

    private void OnCollisionEnter(Collision collision)
    {
        if (!collision.gameObject.CompareTag("Projectile")) return;

        health.TakeDamage(projectileDamage);
        Destroy(collision.gameObject);
    }

    private void OnDied()
    {
        if (ai != null) ai.Die();

        // El cadáver ya no recibe disparos ni bloquea al jugador
        foreach (Collider c in GetComponentsInChildren<Collider>())
        {
            c.enabled = false;
        }

        DropItem();

        if (GameManager.Instance != null)
        {
            GameManager.Instance.AddScore(scoreValue);
            GameManager.Instance.EnemyDefeated();
        }

        Destroy(gameObject, destroyDelay);
    }

    private void DropItem()
    {
        if (dropPrefabs == null || dropPrefabs.Length == 0) return;
        if (Random.value > dropChance) return;

        int index = Random.Range(0, dropPrefabs.Length);
        Instantiate(dropPrefabs[index], transform.position + Vector3.up * 0.5f, Quaternion.identity);
    }
}
