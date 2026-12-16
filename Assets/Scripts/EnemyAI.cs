using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// IA del enemigo con máquina de estados: Chase (perseguir), Attack (atacar) y Dead.
/// Usa un Raycast de línea de visión: no ataca a través de paredes.
/// Para crear tipos de enemigo, hacé variantes del prefab y cambiá estos valores
/// (velocidad, daño) y la vida en el componente Health.
/// El Animator es opcional: si un nombre de parámetro está vacío o no existe, se ignora.
/// </summary>
[RequireComponent(typeof(NavMeshAgent))]
public class EnemyAI : MonoBehaviour
{
    private enum State { Chase, Attack, Dead }

    [Header("Tipo de enemigo")]
    public float moveSpeed = 3.5f;
    public float attackDamage = 10f;

    [Header("Combate")]
    public float attackRange = 1.8f;
    public float attackCooldown = 1f;
    public float eyeHeight = 1f;   // altura del rayo de visión

    [Header("Ataque a distancia (opcional)")]
    public GameObject projectilePrefab;   // si lo dejás vacío, el ataque es cuerpo a cuerpo
    public float shootDelay = 0.4f;       // espera para que el proyectil salga a mitad de la animación
    public Transform firePoint;           // opcional: desde dónde sale el proyectil

    [Header("Navegación")]
    public float repathInterval = 0.2f;

    [Header("Animator (opcional)")]
    public Animator animator;
    public string speedParam = "Speed";      // float
    public string attackTrigger = "Attack";  // trigger
    public string dieBool = "IsDead";        // bool

    private NavMeshAgent agent;
    private Transform target;
    private Health targetHealth;
    private State state = State.Chase;
    private float nextAttackTime;
    private float nextRepathTime;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.speed = moveSpeed;
        if (animator == null) animator = GetComponentInChildren<Animator>();
    }

    void Start()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            target = player.transform;
            targetHealth = player.GetComponentInParent<Health>();
            if (targetHealth == null) targetHealth = player.GetComponentInChildren<Health>();
        }
    }

    void Update()
    {
        if (state == State.Dead || target == null || !agent.isOnNavMesh) return;

        float distance = Vector3.Distance(transform.position, target.position);

        switch (state)
        {
            case State.Chase:
                if (distance <= attackRange && HasLineOfSight())
                {
                    state = State.Attack;
                    agent.isStopped = true;
                }
                else if (Time.time >= nextRepathTime)
                {
                    nextRepathTime = Time.time + repathInterval;
                    agent.SetDestination(target.position);
                }
                break;

            case State.Attack:
                FaceTarget();

                if (distance > attackRange * 1.2f || !HasLineOfSight())
                {
                    state = State.Chase;
                    agent.isStopped = false;
                }
                else if (Time.time >= nextAttackTime)
                {
                    nextAttackTime = Time.time + attackCooldown;
                    Attack();
                }
                break;
        }

        SetFloat(speedParam, agent.velocity.magnitude);
    }

    /// <summary>Raycast hacia el jugador: true si no hay nada en el medio.</summary>
    private bool HasLineOfSight()
    {
        Vector3 origin = transform.position + Vector3.up * eyeHeight;
        Vector3 goal = target.position + Vector3.up * eyeHeight;
        Vector3 direction = goal - origin;

        if (Physics.Raycast(origin, direction.normalized, out RaycastHit hit,
                            direction.magnitude + 0.1f, Physics.DefaultRaycastLayers,
                            QueryTriggerInteraction.Ignore))
        {
            return hit.transform == target || hit.transform.IsChildOf(target);
        }

        return true;
    }

    private void Attack()
    {
        SetTrigger(attackTrigger);

        if (projectilePrefab != null)
        {
            StartCoroutine(ShootAfterDelay());
        }
        else if (targetHealth != null)
        {
            targetHealth.TakeDamage(attackDamage);
        }
    }

    // Corrutina: espera a que la animación llegue al momento del lanzamiento y recién ahí dispara
    private System.Collections.IEnumerator ShootAfterDelay()
    {
        yield return new WaitForSeconds(shootDelay);

        if (state == State.Dead || target == null) yield break;   // murió mientras tiraba
        ShootProjectile();
    }

    private void ShootProjectile()
    {
        Vector3 origin = firePoint != null
            ? firePoint.position
            : transform.position + Vector3.up * eyeHeight + transform.forward * 0.5f;

        Vector3 goal = target.position + Vector3.up * eyeHeight;
        Vector3 direction = (goal - origin).normalized;

        GameObject bullet = Instantiate(projectilePrefab, origin, Quaternion.LookRotation(direction));

        EnemyProjectile projectile = bullet.GetComponent<EnemyProjectile>();
        if (projectile != null) projectile.damage = attackDamage;
    }

    private void FaceTarget()
    {
        Vector3 dir = target.position - transform.position;
        dir.y = 0f;
        if (dir.sqrMagnitude < 0.001f) return;

        Quaternion look = Quaternion.LookRotation(dir);
        transform.rotation = Quaternion.Slerp(transform.rotation, look, 10f * Time.deltaTime);
    }

    /// <summary>Lo llama EnemyHealth cuando la vida llega a 0.</summary>
    public void Die()
    {
        state = State.Dead;
        if (agent.isOnNavMesh) agent.isStopped = true;
        agent.enabled = false;
        SetBool(dieBool, true);
    }

    // --- Helpers de Animator seguros (no tiran error si falta el parámetro) ---
    private bool HasParam(string name, AnimatorControllerParameterType type)
    {
        if (animator == null || string.IsNullOrEmpty(name)) return false;
        foreach (var p in animator.parameters)
            if (p.name == name && p.type == type) return true;
        return false;
    }

    private void SetFloat(string name, float value)
    {
        if (HasParam(name, AnimatorControllerParameterType.Float)) animator.SetFloat(name, value);
    }

    private void SetBool(string name, bool value)
    {
        if (HasParam(name, AnimatorControllerParameterType.Bool)) animator.SetBool(name, value);
    }

    private void SetTrigger(string name)
    {
        if (HasParam(name, AnimatorControllerParameterType.Trigger)) animator.SetTrigger(name);
    }
}