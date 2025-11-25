using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    public enum State
    {
        Idle,
        Walk,
        Attack,
        Die
    }

    [Header("Referencias")]
    [SerializeField] private Transform player;   
    [SerializeField] private Animator animator;  

    private PlayerHealth playerHealth;
    private NavMeshAgent agent;

    [Header("Vida")]
    [SerializeField] private int maxHealth = 100;
    private int currentHealth;
    private bool isDead = false;

    
    public int MaxHealth => maxHealth;
    public int CurrentHealth => currentHealth;

    [Header("Distancias")]
    [SerializeField] private float detectionRange = 15f;
    [SerializeField] private float attackRange = 3f;

    [Header("Ataque")]
    [SerializeField] private int damagePerHit = 20;
    [SerializeField] private float attackCooldown = 1.2f;
    private float lastAttackTime = 0f;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [Tooltip("Sonidos ambientales del zombie (gruñidos, respiración, etc.).")]
    [SerializeField] private AudioClip[] ambientClips;
    [Tooltip("Tiempo mínimo y máximo entre gruñidos.")]
    [SerializeField] private Vector2 ambientIntervalRange = new Vector2(5f, 12f);

    private float nextAmbientTime = 0f;

    private State currentState = State.Idle;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();

        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
                player = playerObj.transform;
        }

        if (player != null)
            playerHealth = player.GetComponent<PlayerHealth>();

        
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        currentHealth = maxHealth;

        
        if (ambientIntervalRange.x <= 0f) ambientIntervalRange.x = 3f;
        if (ambientIntervalRange.y < ambientIntervalRange.x) ambientIntervalRange.y = ambientIntervalRange.x + 2f;
        ScheduleNextAmbientSound();
    }

    private void ScheduleNextAmbientSound()
    {
        nextAmbientTime = Time.time + Random.Range(ambientIntervalRange.x, ambientIntervalRange.y);
    }

    private bool AgentReady()
    {
        return agent != null && agent.enabled && agent.isOnNavMesh;
    }

    private void Update()
    {
        if (isDead) 
        {
            HandleAmbientAudio(); 
            return;
        }
        if (player == null) 
        {
            HandleAmbientAudio();
            return;
        }

        bool canUseAgent = AgentReady();
        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        if (distanceToPlayer <= attackRange)
        {
            HandleAttack(canUseAgent);
        }
        else if (distanceToPlayer <= detectionRange)
        {
            HandleWalk(canUseAgent);
        }
        else
        {
            HandleIdle(canUseAgent);
        }

        UpdateMovementAnimation(canUseAgent);
        HandleAmbientAudio();
    }

    

    private void HandleAmbientAudio()
    {
        if (audioSource == null) return;
        if (ambientClips == null || ambientClips.Length == 0) return;
        if (Time.time < nextAmbientTime) return;
        if (isDead) return; 

        
        

        AudioClip clip = ambientClips[Random.Range(0, ambientClips.Length)];
        audioSource.PlayOneShot(clip);

        ScheduleNextAmbientSound();
    }

    

    private void HandleIdle(bool canUseAgent)
    {
        currentState = State.Idle;

        if (canUseAgent)
        {
            agent.isStopped = true;
            agent.ResetPath();
        }
    }

    private void HandleWalk(bool canUseAgent)
    {
        currentState = State.Walk;

        if (canUseAgent)
        {
            agent.isStopped = false;
            agent.SetDestination(player.position);
        }
    }

    private void HandleAttack(bool canUseAgent)
    {
        currentState = State.Attack;

        if (canUseAgent)
        {
            agent.isStopped = true;
            agent.ResetPath();
        }

        
        Vector3 dir = player.position - transform.position;
        dir.y = 0f;
        if (dir.sqrMagnitude > 0.01f)
        {
            Quaternion targetRot = Quaternion.LookRotation(dir);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Time.deltaTime * 8f);
        }

        
        if (Time.time - lastAttackTime >= attackCooldown)
        {
            lastAttackTime = Time.time;
            DoDamageToPlayer();
        }
    }

    

    private void UpdateMovementAnimation(bool canUseAgent)
    {
        if (animator == null) return;

        bool moving = false;

        if (currentState == State.Walk && canUseAgent && agent != null)
        {
            moving = agent.velocity.sqrMagnitude > 0.05f;
        }

        animator.SetBool("IsMoving", moving);
    }

    

    private void DoDamageToPlayer()
    {
        if (playerHealth == null) return;

        playerHealth.TakeDamage(damagePerHit);
        Debug.Log("Enemy pegó al player. Daño: " + damagePerHit);

        if (animator != null)
            animator.SetTrigger("Attack");
    }

    

    public void TakeDamage(int damageAmount)
    {
        if (isDead) return;

        currentHealth -= damageAmount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        Debug.Log("Enemy recibió daño. Vida actual: " + currentHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        if (isDead) return;
        isDead = true;
        currentState = State.Die;

        bool canUseAgent = AgentReady();

        if (canUseAgent)
        {
            agent.isStopped = true;
            agent.ResetPath();
            agent.enabled = false;
        }

        if (animator != null)
        {
            animator.SetBool("IsMoving", false);
            animator.SetTrigger("Die");
        }

        Debug.Log("Enemy murió");

        if (RoundManager.Instance != null)
            RoundManager.Instance.EnemyDied();

        Destroy(gameObject, 3f);
    }

    

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}


