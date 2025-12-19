using UnityEngine;
using UnityEngine.AI;

public class PlayerHealth : MonoBehaviour
{
    [Header("Audio")] // BARU
    public AudioSource audioSource; // BARU
    public AudioClip hurtSound;     // BARU: Masukkan suara rintihan/sakit
    public bool isDead = false;

    public int maxHealth = 100;
    public int currentHealth;
    public Animator animator;


    void Start()
    {
        currentHealth = maxHealth;
        if (audioSource == null) audioSource = GetComponent<AudioSource>();
    }


    public void ResetHealth()
    {
        currentHealth = maxHealth;
        isDead = false;

        // --- PERBAIKAN ANIMASI DI SINI ---
        if (animator != null)
        {
            // Rebind() memaksa Animator kembali ke posisi Start/Entry state
            // Ini akan bikin player langsung berdiri tegak lagi
            animator.Rebind(); 
            animator.Update(0f); 
        }
        
        // Nyalakan kembali Collider biar bisa dipukul musuh lagi
        GetComponent<Collider>().enabled = true;
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return; 

        currentHealth -= damage;
        // Debug.Log("Player Terluka! Sisa HP: " + currentHealth);

        if (audioSource && hurtSound)
        {
            audioSource.PlayOneShot(hurtSound);
        }

        if (currentHealth <= 0)
        {
            Die();
        }
        else
        {
            // Mainkan animasi hit (pastikan nama parameter 'getHit' benar di Animator)
            if(animator != null) animator.SetTrigger("getHit");
        }
    }

    void Die()
    {
        if (isDead) return;
        
        Debug.Log("Player Mati!");
        isDead = true; 
        
        if(animator != null) animator.SetTrigger("die");

        // Matikan Collider biar musuh gak bisa pukul mayat
        GetComponent<Collider>().enabled = false;

        // Panggil Game Manager buat Respawn
        if (GameManager.instance != null)
        {
            GameManager.instance.RespawnPlayer(this.gameObject);
        }
    }
}