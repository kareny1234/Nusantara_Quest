using UnityEngine;
using UnityEngine.AI;

public class EnemyController : MonoBehaviour
{
    [Header("Referensi")]
    public Transform playerTarget;
    public NavMeshAgent agent;
    public Animator animator;

    [Header("Statistik")]
    public float chaseSpeed = 4f;   // Kecepatan saat mengejar (Lari)
    public float patrolSpeed = 2f;  // Kecepatan saat patroli (Jalan santai)
    public int enemyDamage = 10;

    [Header("Jarak Deteksi")]
    public float chaseDistance = 10f;
    public float attackDistance = 2.5f;

    [Header("Cooldown Serangan")] // --- BARU ---
    public float attackRate = 1f; // Serang 1 detik sekali
    private float nextAttackTime = 0f;

    [Header("Pengaturan Patroli (Pos)")]
    public float patrolRadius = 6f; // Seberapa jauh dia boleh jalan dari pos awal
    public float minWaitTime = 3f;  // Waktu tunggu minimal di satu titik
    public float maxWaitTime = 6f;  // Waktu tunggu maksimal
    private Vector3 startPos;       // Posisi pos awal (disimpan otomatis)
    private float patrolTimer;      // Timer untuk menunggu

    [Header("Pengaturan Idle Random")]
    private float idleAnimTimer;    // Timer khusus untuk animasi idle
    public float minIdleAnimTime = 3f;
    public float maxIdleAnimTime = 8f;

    void Start()
    {
        if (agent == null) agent = GetComponent<NavMeshAgent>();
        if (animator == null) animator = GetComponent<Animator>();


        startPos = transform.position;

        ResetPatrolTimer();
        ResetIdleAnimTimer();
    }

    void Update()
    {
        if (playerTarget == null) return;

        // --- TAMBAHAN BARU: CEK APAKAH PLAYER MATI? ---
        PlayerHealth pHealth = playerTarget.GetComponent<PlayerHealth>();
        if (pHealth != null && pHealth.isDead) 
        {
            // Kalau player mati, musuh diam aja (Patroli atau Idle)
            agent.isStopped = true;
            animator.SetBool("isChasing", false);
            animator.SetBool("isAttacking", false);
            return; // Stop baca kode di bawah
        }
        // ----------------------------------------------

        float distance = Vector3.Distance(transform.position, playerTarget.position);

        if (distance <= attackDistance)
        {
            Attack();
        }
        else if (distance <= chaseDistance)
        {
            Chase();
        }
        else
        {
            Patrol(); 
        }
    }

    void Chase()
    {
        agent.isStopped = false;
        agent.speed = chaseSpeed; // Lari cepat
        agent.SetDestination(playerTarget.position);

        animator.SetBool("isChasing", true);
        animator.SetBool("isAttacking", false);
    }

    void Attack()
    {
        if (!agent.isActiveAndEnabled || !agent.isOnNavMesh) return; 

        agent.isStopped = true; // Baris ini yang tadinya bikin error
        transform.LookAt(playerTarget);

        // Cek lagi sebelum animasi nyerang
        PlayerHealth pHealth = playerTarget.GetComponent<PlayerHealth>();
        if (pHealth != null && pHealth.isDead) return;

        animator.SetBool("isChasing", false);
        animator.SetBool("isAttacking", true);

        if (Time.time >= nextAttackTime)
        {
            if (pHealth != null)
            {
                pHealth.TakeDamage(enemyDamage);
            }
            nextAttackTime = Time.time + 1f / attackRate;
        }
    }

    void Patrol()
    {
        agent.speed = patrolSpeed; // Jalan lebih pelan saat patroli

        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
        {
            agent.isStopped = true;

            animator.SetBool("isChasing", false);
            animator.SetBool("isAttacking", false);

            HandleRandomIdleAnimation();

            patrolTimer -= Time.deltaTime;

            if (patrolTimer <= 0)
            {

                Vector3 newPos = RandomNavSphere(startPos, patrolRadius, -1);
                agent.SetDestination(newPos);
                agent.isStopped = false;

                ResetPatrolTimer();
            }
        }
        else
        {
            agent.isStopped = false;

            animator.SetBool("isChasing", true);
            animator.SetBool("isAttacking", false);
        }
    }

    void HandleRandomIdleAnimation()
    {
        idleAnimTimer -= Time.deltaTime;
        if (idleAnimTimer <= 0)
        {
            int randomPick = Random.Range(0, 2);
            if (randomPick == 0) animator.SetTrigger("triggerIdle2");
            else animator.SetTrigger("triggerIdle3");

            ResetIdleAnimTimer();
        }
    }

    public static Vector3 RandomNavSphere(Vector3 origin, float dist, int layermask)
    {
        Vector3 randDirection = Random.insideUnitSphere * dist;
        randDirection += origin;
        NavMeshHit navHit;
        NavMesh.SamplePosition(randDirection, out navHit, dist, layermask);
        return navHit.position;
    }

    void ResetPatrolTimer()
    {
        patrolTimer = Random.Range(minWaitTime, maxWaitTime);
    }

    void ResetIdleAnimTimer()
    {
        idleAnimTimer = Random.Range(minIdleAnimTime, maxIdleAnimTime);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, chaseDistance);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackDistance);

        Gizmos.color = Color.blue;
        Vector3 center = Application.isPlaying ? startPos : transform.position;
        Gizmos.DrawWireSphere(center, patrolRadius);
    }
}