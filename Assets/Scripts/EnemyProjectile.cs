using UnityEngine;

/// <summary>
/// Proyectil que dispara un enemigo a distancia. Avanza en línea recta y daña al jugador.
/// Va en un prefab con un Collider "Is Trigger" y un Rigidbody "Is Kinematic" (sin gravedad).
/// No le pongas el tag "Projectile" (ese es el de las balas del jugador).
/// </summary>
public class EnemyProjectile : MonoBehaviour
{
    public float speed = 12f;
    public float lifetime = 5f;
    public float damage = 10f;   // lo pisa EnemyAI con su Attack Damage

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        transform.position += transform.forward * speed * Time.deltaTime;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.isTrigger) return;                 // ignora pickups y otros triggers
        if (other.CompareTag("Enemy")) return;       // no se choca con otros enemigos

        if (other.CompareTag("Player"))
        {
            Health health = other.GetComponentInParent<Health>();
            if (health != null) health.TakeDamage(damage);
        }

        Destroy(gameObject);                         // desaparece al chocar con jugador o pared
    }
}
