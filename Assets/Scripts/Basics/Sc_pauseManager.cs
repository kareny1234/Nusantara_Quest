using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class Sc_pauseManager : MonoBehaviour
{
    public static Sc_pauseManager Instance { get; private set; }
    public bool isPaused = false;

    [Header("Panel Referensi")]
    public GameObject pauseMenuPanel;
    public string mainMenuSceneName = "Menu";

    [Header("Audio")]
    public AudioSource uiAudioSource;
    public AudioClip clickSound;

    void Awake()
    {
        if (Instance != null && Instance != this) Destroy(gameObject);
        else Instance = this;
    }

    void Start()
    {
        if (pauseMenuPanel != null) pauseMenuPanel.SetActive(false);

        Time.timeScale = 1f;
        isPaused = false;

        if (uiAudioSource == null) uiAudioSource = gameObject.AddComponent<AudioSource>();

        // KITA HAPUS pengaturan kursor di sini.
        // Biarkan script 'Sc_Camera' yang mengunci kursor saat Start().
        // Jadi tidak ada konflik/rebutan siapa yang ngunci duluan.
    }

    void Update()
    {
        // Gunakan tombol ESCAPE di keyboard untuk Pause (Standar Game PC)
        // Jangan mengandalkan klik tombol di layar saat gameplay sedang jalan.
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused) ResumeGame();
            else PauseGame();
        }
    }

    public void PauseGame()
    {
        isPaused = true;
        pauseMenuPanel.SetActive(true);
        Time.timeScale = 0f;

        // SAAT PAUSE: Munculkan Kursor (Bebaskan mouse)
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void ResumeGame()
    {
        PlayClickSound();

        isPaused = false;
        pauseMenuPanel.SetActive(false);
        Time.timeScale = 1f;

        // Lepas fokus dari tombol UI (Penting agar tidak nyangkut)
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);

        // --- LOGIKA PENGEMBALIAN KURSOR ---

        // Cek dulu, apakah kita sedang interaksi sama NPC?
        // Kalau iya, jangan sembunyikan kursor.
        bool isInteracting = false;
        if (InteractionManager.instance != null && InteractionManager.instance.isInteracting)
        {
            isInteracting = true;
        }

        if (isInteracting)
        {
            // Kalau lagi dialog/kuis, kursor TETAP MUNCUL
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else
        {
            // Kalau main biasa (jalan-jalan), KURSOR DIKUNCI & HILANG
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    public void LoadMainMenu()
    {
        PlayClickSound();
        
        Time.timeScale = 1f;
        isPaused = false;

        // 1. Hancurkan GameManager (Biar Koin Reset & gak numpuk)
        if (GameManager.instance != null)
        {
            Destroy(GameManager.instance.gameObject);
        }

        // 2. Hancurkan Sc_soundManager (Biar Musik Mati Total & gak nabrak pas main lagi)
        if (Sc_soundManager.Instance != null)
        {
            Destroy(Sc_soundManager.Instance.gameObject);
        }

        // 3. Reset Cursor
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        SceneManager.LoadScene(mainMenuSceneName);
    }

    private void PlayClickSound()
    {
        if (uiAudioSource != null && clickSound != null) uiAudioSource.PlayOneShot(clickSound);
    }
}