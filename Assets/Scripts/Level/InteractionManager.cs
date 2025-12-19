using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class InteractionManager : MonoBehaviour
{
    public static InteractionManager instance;

    [Header("Panel Umum")]
    public GameObject dialoguePanel;
    public GameObject preQuizPanel;
    public GameObject interactPromptPanel;
    public GameObject feedbackPanel;
    public GameObject nextButtonTutorial;

    public GameObject victoryPanel;

    [Header("UI Komponen")]
    public TextMeshProUGUI dialogueText;
    public TextMeshProUGUI preQuizText;
    public TextMeshProUGUI feedbackText;
    
    [TextArea] public string preQuizMessage = "Apakah kamu siap?";

    [Header("Pengaturan")]
    public float typingSpeed = 0.04f;
    public int coinsPerQuiz = 100;

    [Header("AUDIO SETTINGS")]
    public AudioSource uiAudioSource;
    public AudioClip typingSound;
    public AudioClip successSound;
    public AudioClip failureSound;

    public bool isInteracting { get; private set; }
    private NPCPosController currentNPC;
    private Queue<string> sentences;
    private bool wasQuizSuccessful;

    void Awake()
    {
        if (instance == null) instance = this;
        else Destroy(gameObject);
        
        sentences = new Queue<string>();

        if (uiAudioSource == null)
        {
            uiAudioSource = gameObject.AddComponent<AudioSource>();
            uiAudioSource.playOnAwake = false;
        }
    }

    public void StartInteraction(NPCPosController npc)
    {
        dialoguePanel.SetActive(false);
        preQuizPanel.SetActive(false);
        feedbackPanel.SetActive(false);

        isInteracting = true;
        currentNPC = npc;
        ShowCursor();
        StartDialogue(npc.dialogAwal);
    }

    void StartDialogue(DialogueData dialogue)
    {
        if (nextButtonTutorial) nextButtonTutorial.SetActive(false);
        
        dialoguePanel.SetActive(true);
        sentences.Clear();
        
        Transform nextBtn = dialoguePanel.transform.Find("NextButton");
        if(nextBtn) nextBtn.gameObject.SetActive(true);

        foreach (string sentence in dialogue.kalimat) sentences.Enqueue(sentence);
        DisplayNextSentence();
    }

    public void DisplayNextSentence()
    {
        // RESET TOTAL
        StopAllCoroutines(); 
        StopTypingAudio(); 

        if (sentences.Count == 0) 
        { 
            EndDialogue(); 
            return; 
        }
        
        StartCoroutine(TypeSentence(sentences.Dequeue()));
    }

    private void StopTypingAudio()
    {
        if (uiAudioSource != null)
        {
            uiAudioSource.Stop();
            uiAudioSource.loop = false; 
        }
    }

    IEnumerator TypeSentence(string sentence)
    {
        dialogueText.text = "";

        if (uiAudioSource != null && typingSound != null)
        {
            uiAudioSource.clip = typingSound;
            uiAudioSource.loop = true; 
            uiAudioSource.pitch = 1f;
            uiAudioSource.Play();      
        }

        foreach (char letter in sentence.ToCharArray())
        {
            dialogueText.text += letter;
            yield return new WaitForSeconds(typingSpeed);
        }

        StopTypingAudio();
    }

    void EndDialogue()
    {
        StopAllCoroutines();
        StopTypingAudio();
        dialoguePanel.SetActive(false);

        if (currentNPC != null && currentNPC.skipPreQuizPanel)
        {
            OnClickStartQuiz();
        }
        else
        {
            if (preQuizPanel != null) 
            {
                preQuizPanel.SetActive(true);
                isInteracting = true; 
                ShowCursor();
            }
            else 
            {
                OnClickStartQuiz();
            }
        }
    }

    // --- FUNGSI TOMBOL LANJUT ---
    public void OnClickStartQuiz()
    {
        StopTypingAudio(); // Pastikan audio mati
        preQuizPanel.SetActive(false);
        HideCursor(); 
        if (currentNPC != null) currentNPC.JalankanKuis();
    }

    public void CancelQuiz()
    {
        StopTypingAudio();
        preQuizPanel.SetActive(false);
        isInteracting = false;
        HideCursor();
        if (currentNPC != null) { currentNPC.ResetInteraction(); currentNPC = null; }
    }

    // --- BAGIAN UCAPAN SELAMAT DI SINI ---
    public void HandleQuizSuccess()
    {
        StopTypingAudio();
        if (currentNPC == null) return;
        wasQuizSuccessful = true;
        isInteracting = true; 
        ShowCursor();

        // Tambah Koin
        int currentCoins = PlayerPrefs.GetInt("coins", 0);
        currentCoins += coinsPerQuiz;
        PlayerPrefs.SetInt("coins", currentCoins);
        PlayerPrefs.Save();
        
        if (CoinDisplayManager.instance != null) CoinDisplayManager.instance.RefreshCoins();
        if (GameManager.instance != null) GameManager.instance.TambahKoin(coinsPerQuiz);

        // --- GANTI TEKS UCAPAN DI SINI ---
        string successMessage;
        
        // Cek apakah nama Scene-nya "HowToPlay" (Pastikan ejaan sama persis dengan di Unity)
        if (SceneManager.GetActiveScene().name == "HowToPlay")
        {
            successMessage = "Tutorial Selesai! Siapkan dirimu mengumpulkan 400 Koin.\n\nTips: Jalan ke Pos selanjutnya terkunci? TEMBAK dan kalahkan musuh untuk membukanya!";
        }
        else
        {
            // Ucapan untuk level biasa
            successMessage = $"Selamat!\nKamu berhasil menyelesaikan Pos ini!\n+{coinsPerQuiz} Koin ditambahkan.";
        }

        feedbackText.text = successMessage;
        feedbackPanel.SetActive(true);
        dialoguePanel.SetActive(false);

        if (uiAudioSource != null && successSound != null) 
        {
            uiAudioSource.pitch = 1f;
            uiAudioSource.PlayOneShot(successSound);
        }
    }

    public void HandleQuizFailure(string reason)
    {
        StopTypingAudio();
        if (currentNPC == null) return;
        wasQuizSuccessful = false;
        
        preQuizPanel.SetActive(true);
        dialoguePanel.SetActive(false);
        
        isInteracting = true; 
        ShowCursor();

        if (uiAudioSource != null && failureSound != null) 
        {
            uiAudioSource.pitch = 1f;
            uiAudioSource.PlayOneShot(failureSound);
        }
    }

    public void CloseFeedbackPanel()
    {
        // 1. Matikan Audio biar bersih
        StopTypingAudio();
        
        // 2. Tutup Panel
        feedbackPanel.SetActive(false);
        dialoguePanel.SetActive(false);

        // --- LOGIKA PINDAH SCENE ---
        // Cek apakah kita sedang di scene "HowToPlay"?
        // Pastikan nama scene di dalam kutip SAMA PERSIS dengan di folder Scenes kamu
        if (SceneManager.GetActiveScene().name == "HowToPlay")
        {
            // Langsung pindah ke Main Menu
            SceneManager.LoadScene("Menu"); 
            return; // Stop script di sini, gak perlu lanjut ke bawah
        }
        // ---------------------------

        // Logic normal untuk scene lain (Level 1, dst)
        if (wasQuizSuccessful)
        {
            if (currentNPC != null) currentNPC.SelesaikanPos(); 
        }
        else
        {
            if (currentNPC != null) currentNPC.ResetInteraction();
        }

        currentNPC = null; 
        isInteracting = false; 
        HideCursor();
    }

    public void CloseVictoryPanel()
    {
        if (victoryPanel != null) victoryPanel.SetActive(false);
        isInteracting = false;
        HideCursor();
    }

    public void ShowCursor() { Cursor.lockState = CursorLockMode.None; Cursor.visible = true; }
    private void HideCursor() { Cursor.lockState = CursorLockMode.Locked; Cursor.visible = false; }
    public void ShowInteractPrompt() { if (interactPromptPanel) interactPromptPanel.SetActive(true); }
    public void HideInteractPrompt() { if (interactPromptPanel) interactPromptPanel.SetActive(false); }
    public void LoadIntroduction() { SceneManager.LoadScene("Introduction"); }
}