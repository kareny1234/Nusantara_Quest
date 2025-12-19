using UnityEngine;

public class SimpleFootsteps : MonoBehaviour
{
    [Header("Audio Settings")]
    public AudioSource footstepSource; // Audio Source khusus kaki
    public AudioClip[] footstepClips;  // Kumpulan suara langkah (bisa lebih dari 1 biar variasi)
    
    [Header("Settings")]
    public float stepRate = 0.5f; // Jarak waktu antar langkah (detik)
    public float walkThreshold = 0.1f; // Batas minimal dianggap "bergerak"

    private float nextStepTime = 0f;
    private CharacterController characterController; // Kalau pakai CharacterController
    private Rigidbody rb; // Kalau pakai Rigidbody

    void Start()
    {
        // Otomatis cari komponen gerak
        characterController = GetComponent<CharacterController>();
        rb = GetComponent<Rigidbody>();

        // Buat AudioSource kalau lupa pasang
        if (footstepSource == null)
        {
            footstepSource = gameObject.AddComponent<AudioSource>();
            footstepSource.spatialBlend = 1f; // Biar 3D (opsional kalau First Person)
        }
    }

    void Update()
    {
        if (IsMoving() && Time.time >= nextStepTime)
        {
            PlayFootstep();
            nextStepTime = Time.time + stepRate;
        }
    }

    bool IsMoving()
    {
        // Cek input keyboard (WASD / Panah)
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        // Jika input lebih besar dari 0, berarti player sedang menekan tombol
        return Mathf.Abs(h) > walkThreshold || Mathf.Abs(v) > walkThreshold;
    }

    void PlayFootstep()
    {
        if (footstepClips.Length == 0) return;

        // Pilih suara acak biar gak bosen denger "tak tak tak" yang sama persis
        int randomIndex = Random.Range(0, footstepClips.Length);
        
        // Sedikit variasi pitch biar natural
        footstepSource.pitch = Random.Range(0.8f, 1.2f);
        footstepSource.PlayOneShot(footstepClips[randomIndex]);
    }
}