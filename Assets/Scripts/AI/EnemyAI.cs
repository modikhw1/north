using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// Base class for AI-controlled enemies
/// </summary>
[RequireComponent(typeof(NavMeshAgent))]
public class EnemyAI : MonoBehaviour, IDamageable
{
    public enum AIState
    {
        Idle,
        Patrol,
        Chase,
        Attack,
        Search,
        Flee,
        Dead
    }

    [Header("AI Settings")]
    [SerializeField] protected AIState currentState = AIState.Idle;
    [SerializeField] protected float detectionRange = 15f;
    [SerializeField] protected float attackRange = 2f;
    [SerializeField] protected float fieldOfView = 120f;
    [SerializeField] protected float searchDuration = 5f;

    [Header("Movement")]
    [SerializeField] protected float walkSpeed = 3f;
    [SerializeField] protected float runSpeed = 6f;
    [SerializeField] protected float rotationSpeed = 5f;

    [Header("Combat")]
    [SerializeField] protected float maxHealth = 100f;
    [SerializeField] protected float currentHealth;
    [SerializeField] protected float attackDamage = 10f;
    [SerializeField] protected float attackCooldown = 1.5f;

    [Header("Patrol")]
    [SerializeField] protected Transform[] patrolPoints;
    [SerializeField] protected float patrolWaitTime = 2f;

    protected NavMeshAgent agent;
    protected Transform player;
    protected Animator animator;

    protected int currentPatrolIndex = 0;
    protected float patrolWaitTimer = 0f;
    protected float searchTimer = 0f;
    protected float attackTimer = 0f;
    protected Vector3 lastKnownPlayerPosition;
    protected bool isDead = false;

    // Events
    public event System.Action<float, float> OnHealthChanged;
    public event System.Action OnDeath;

    protected virtual void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
    }

    protected virtual void Start()
    {
        currentHealth = maxHealth;
        player = GameObject.FindGameObjectWithTag("Player")?.transform;

        if (patrolPoints.Length > 0)
        {
            currentState = AIState.Patrol;
        }
    }

    protected virtual void Update()
    {
        if (isDead) return;

        attackTimer -= Time.deltaTime;

        switch (currentState)
        {
            case AIState.Idle:
                UpdateIdle();
                break;
            case AIState.Patrol:
                UpdatePatrol();
                break;
            case AIState.Chase:
                UpdateChase();
                break;
            case AIState.Attack:
                UpdateAttack();
                break;
            case AIState.Search:
                UpdateSearch();
                break;
            case AIState.Flee:
                UpdateFlee();
                break;
        }

        UpdateAnimations();
    }

    protected virtual void UpdateIdle()
    {
        if (CanSeePlayer())
        {
            SetState(AIState.Chase);
        }
    }

    protected virtual void UpdatePatrol()
    {
        if (CanSeePlayer())
        {
            SetState(AIState.Chase);
            return;
        }

        if (patrolPoints.Length == 0) return;

        agent.speed = walkSpeed;

        if (!agent.pathPending && agent.remainingDistance < 0.5f)
        {
            patrolWaitTimer += Time.deltaTime;

            if (patrolWaitTimer >= patrolWaitTime)
            {
                patrolWaitTimer = 0f;
                currentPatrolIndex = (currentPatrolIndex + 1) % patrolPoints.Length;
                agent.SetDestination(patrolPoints[currentPatrolIndex].position);
            }
        }
    }

    protected virtual void UpdateChase()
    {
        if (player == null)
        {
            SetState(AIState.Search);
            return;
        }

        if (CanSeePlayer())
        {
            lastKnownPlayerPosition = player.position;
            agent.speed = runSpeed;
            agent.SetDestination(player.position);

            float distanceToPlayer = Vector3.Distance(transform.position, player.position);

            if (distanceToPlayer <= attackRange)
            {
                SetState(AIState.Attack);
            }
        }
        else
        {
            SetState(AIState.Search);
        }
    }

    protected virtual void UpdateAttack()
    {
        if (player == null)
        {
            SetState(AIState.Idle);
            return;
        }

        agent.SetDestination(transform.position); // Stop moving

        // Face the player
        Vector3 lookDir = (player.position - transform.position).normalized;
        lookDir.y = 0;
        if (lookDir != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(lookDir);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }

        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        if (distanceToPlayer > attackRange * 1.2f)
        {
            SetState(AIState.Chase);
            return;
        }

        if (attackTimer <= 0)
        {
            PerformAttack();
            attackTimer = attackCooldown;
        }
    }

    protected virtual void UpdateSearch()
    {
        agent.speed = walkSpeed;
        agent.SetDestination(lastKnownPlayerPosition);

        if (CanSeePlayer())
        {
            SetState(AIState.Chase);
            return;
        }

        if (!agent.pathPending && agent.remainingDistance < 1f)
        {
            searchTimer += Time.deltaTime;

            if (searchTimer >= searchDuration)
            {
                searchTimer = 0f;
                SetState(patrolPoints.Length > 0 ? AIState.Patrol : AIState.Idle);
            }
        }
    }

    protected virtual void UpdateFlee()
    {
        if (player == null)
        {
            SetState(AIState.Idle);
            return;
        }

        Vector3 fleeDirection = (transform.position - player.position).normalized;
        Vector3 fleePosition = transform.position + fleeDirection * 10f;

        NavMeshHit hit;
        if (NavMesh.SamplePosition(fleePosition, out hit, 10f, NavMesh.AllAreas))
        {
            agent.SetDestination(hit.position);
        }
    }

    protected virtual void PerformAttack()
    {
        if (animator != null)
        {
            animator.SetTrigger("Attack");
        }

        // Deal damage to player
        if (player != null)
        {
            IDamageable damageable = player.GetComponent<IDamageable>();
            damageable?.TakeDamage(attackDamage, transform.position, transform.forward);
        }
    }

    protected virtual bool CanSeePlayer()
    {
        if (player == null) return false;

        Vector3 directionToPlayer = player.position - transform.position;
        float distanceToPlayer = directionToPlayer.magnitude;

        // Check distance
        if (distanceToPlayer > detectionRange) return false;

        // Check field of view
        float angle = Vector3.Angle(transform.forward, directionToPlayer);
        if (angle > fieldOfView / 2f) return false;

        // Check line of sight
        RaycastHit hit;
        if (Physics.Raycast(transform.position + Vector3.up, directionToPlayer.normalized, out hit, detectionRange))
        {
            if (hit.collider.CompareTag("Player"))
            {
                return true;
            }
        }

        return false;
    }

    protected virtual void SetState(AIState newState)
    {
        if (currentState == newState) return;

        currentState = newState;
        searchTimer = 0f;
    }

    protected virtual void UpdateAnimations()
    {
        if (animator == null) return;

        animator.SetFloat("Speed", agent.velocity.magnitude);
        animator.SetBool("IsChasing", currentState == AIState.Chase);
    }

    public virtual void TakeDamage(float damage)
    {
        if (isDead) return;

        currentHealth -= damage;
        OnHealthChanged?.Invoke(currentHealth, maxHealth);

        if (animator != null)
        {
            animator.SetTrigger("Hit");
        }

        // Alert to player position
        if (player != null)
        {
            lastKnownPlayerPosition = player.position;
            if (currentState != AIState.Attack)
            {
                SetState(AIState.Chase);
            }
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public virtual void TakeDamage(float damage, Vector3 hitPoint, Vector3 hitDirection)
    {
        TakeDamage(damage);
    }

    protected virtual void Die()
    {
        isDead = true;
        currentState = AIState.Dead;
        agent.enabled = false;

        if (animator != null)
        {
            animator.SetTrigger("Die");
        }

        OnDeath?.Invoke();

        // Disable collider
        Collider col = GetComponent<Collider>();
        if (col != null) col.enabled = false;

        // Optionally destroy after delay
        Destroy(gameObject, 5f);
    }

    void OnDrawGizmosSelected()
    {
        // Detection range
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);

        // Attack range
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);

        // Field of view
        Gizmos.color = Color.blue;
        Vector3 leftBound = Quaternion.Euler(0, -fieldOfView / 2, 0) * transform.forward * detectionRange;
        Vector3 rightBound = Quaternion.Euler(0, fieldOfView / 2, 0) * transform.forward * detectionRange;
        Gizmos.DrawLine(transform.position, transform.position + leftBound);
        Gizmos.DrawLine(transform.position, transform.position + rightBound);
    }
}
