using UnityEngine;
using UnityEngine.AI;

public class RecieveDamage : MonoBehaviour
{
    public NavMeshAgent agent;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Projectile"))
        {
            Debug.Log("Receive damage from projectile!");

            // Notificar al GameManager que un enemigo fue destruido
            if (GameManager.Instance != null)
            {
                GameManager.Instance.EnemyDefeated();
            }

            Destroy(collision.gameObject);
            Destroy(gameObject);
        }
    }
}