using UnityEngine;
using UnityEngine.AI; // Wajib ada kalau pakai NavMeshAgent

public class EnemyHealth : MonoBehaviour
{
    [Header("Status")]
    public int maxHealth = 100;
    private int currentHealth;

    [Header("Komponen")]
    public Animator animator;
    public Collider myCollider; // Drag Capsule/Box Collider musuh ke sini
    public NavMeshAgent agent;


    // Simpan posisi awal buat reset posisi kalau perlu (Opsional)
    private Vector3 startPosition;
    private Quaternion startRotation;

    void Start()
    {
        // Simpan posisi spawn biar pas reset balik ke tempat asal
        startPosition = transform.position;
        startRotation = transform.rotation;
        
        // Otomatis cari komponen kalau lupa drag
        if (animator == null) animator = GetComponent<Animator>();
        if (myCollider == null) myCollider = GetComponent<Collider>();

        ResetEnemy(); // Pastikan status penuh saat mulai
    }

    // --- FUNGSI INI YANG HILANG (PENYEBAB ERROR) ---
    public void ResetEnemy()
    {
        currentHealth = maxHealth;
        
        // 1. Reset Posisi (Opsional, biar musuh balik ke pos jaga)
        transform.position = startPosition;
        transform.rotation = startRotation;

        // 2. Reset Animasi
        if(animator != null) 
        {
            animator.Rebind(); // Paksa reset animasi ke awal
            animator.Update(0f);
        }

        // 3. Hidupkan Komponen Fisik
        if(myCollider != null) myCollider.enabled = true;
        
        // 4. Pastikan Script & Object Aktif
        this.enabled = true;
        gameObject.SetActive(true);
        
        // 5. Kalau pakai NavMeshAgent (AI), reset juga biar gak error
        NavMeshAgent agent = GetComponent<NavMeshAgent>();
        if (agent != null) 
        {
            agent.enabled = true;
            agent.isStopped = false;
        }

        Debug.Log("Musuh di-reset: " + gameObject.name);
    }
    // ------------------------------------------------

    public void TakeDamage(int damage)
    {
        if (currentHealth <= 0) return; // Kalau udah mati, abaikan

        currentHealth -= damage;
        
        // Animasi Hit (Opsional)
        if(animator != null) animator.SetTrigger("getHit");

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        // 1. Matikan komponen biar gak bisa nyerang/dipukul lagi
        if(myCollider != null) myCollider.enabled = false;
        if(animator != null) animator.SetTrigger("die");
        
        // 1. Matikan Script Controller DULUAN (Biar dia diem total)
        EnemyController controller = GetComponent<EnemyController>();
        if (controller != null) controller.enabled = false; 

        // 2. Baru matikan Agent-nya
        if (agent != null) agent.enabled = false;

        // 2. LAPOR KE GAME MANAGER (Penting buat buka Pos selanjutnya)
        if (GameManager.instance != null)
        {
            GameManager.instance.LaporMusuhMati();
        }

        // 3. Matikan object ini setelah 2 detik (JANGAN DESTROY)
        // Kita pakai Invoke biar mayatnya hilang pelan-pelan
        Invoke("SembunyikanMayat", 2f);
    }

    void SembunyikanMayat()
    {
        gameObject.SetActive(false); // Cuma disembunyikan, biar bisa di-ResetEnemy() nanti
    }
}