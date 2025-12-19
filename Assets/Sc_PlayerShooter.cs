using UnityEngine;

public class Sc_PlayerShooter : MonoBehaviour
{
    [Header("Settings")]
    public Camera mainCamera;
    public int gunDamage = 25;
    public float fireRange = 50f;

    [Header("Scope UI")]
    public GameObject crosshairUI;    // Titik tengah biasa
    public GameObject scopeOverlayUI; // Layar sniper
    public float defaultFOV = 60f;
    public float scopedFOV = 20f;

    [Header("Audio")] // --- BAGIAN BARU (AUDIO) ---
    public AudioSource audioSource;
    public AudioClip shootSound;

    private bool isScoped = false;
    private PlayerHealth myHealth; // Referensi ke kesehatan diri sendiri

    void Start()
    {
        if (mainCamera == null) mainCamera = Camera.main;
        defaultFOV = mainCamera.fieldOfView;
        myHealth = GetComponent<PlayerHealth>(); // Ambil script health
        
        // --- BAGIAN BARU (Cari Audio Source otomatis kalau lupa drag) ---
        if (audioSource == null) audioSource = GetComponent<AudioSource>();
        
        UpdateUI();
    }

    void Update()
    {
        // Kalau kita mati, gak bisa nembak/scope
        if (myHealth != null && myHealth.isDead) 
        {
            // Pastikan UI Scope mati kalau tiba-tiba mati pas ngeker
            if(isScoped) { isScoped = false; UpdateUI(); }
            return; 
        }

        // --- INPUT R (HOLD/TAHAN) ---
        // Input.GetKey = True selama ditahan, False saat dilepas
        bool currentlyHoldingR = Input.GetKey(KeyCode.R);

        // Hanya update jika status berubah (supaya tidak berat)
        if (isScoped != currentlyHoldingR)
        {
            isScoped = currentlyHoldingR;
            UpdateUI();
        }
        // ----------------------------------------

        // Logic Zoom Kamera
        float targetFOV = isScoped ? scopedFOV : defaultFOV;
        mainCamera.fieldOfView = Mathf.Lerp(mainCamera.fieldOfView, targetFOV, Time.deltaTime * 10f);

        // 2. INPUT SPASI = TEMBAK (Hanya bisa pas Scope)
        if (isScoped && Input.GetKeyDown(KeyCode.Space))
        {
            Shoot();
        }
    }

    void UpdateUI()
    {
        if (crosshairUI) crosshairUI.SetActive(!isScoped);
        if (scopeOverlayUI) scopeOverlayUI.SetActive(isScoped);
    }

    void Shoot()
    {
        // --- BAGIAN BARU (PLAY SOUND) ---
        if (audioSource != null && shootSound != null)
        {
            audioSource.PlayOneShot(shootSound);
        }

        RaycastHit hit;
        // Tembak garis lurus dari tengah kamera
        if (Physics.Raycast(mainCamera.transform.position, mainCamera.transform.forward, out hit, fireRange))
        {
            Debug.Log("Nembak kena: " + hit.transform.name);

            // Cek apakah kena script EnemyHealth temanmu?
            EnemyHealth enemy = hit.transform.GetComponent<EnemyHealth>();
            if (enemy != null)
            {
                enemy.TakeDamage(gunDamage);
            }
        }
    }
}