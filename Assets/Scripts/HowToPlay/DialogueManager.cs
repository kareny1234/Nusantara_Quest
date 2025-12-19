using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance { get; private set; }
    public static event Action<Conversation> OnDialogueStart;
    public static event Action OnDialogueEnd;

    [Header("UI Components")]
    public GameObject dialogeBoxPanel;
    public TextMeshProUGUI dialogueText;

    [Header("Audio Settings")]
    public AudioSource uiAudioSource;
    public AudioClip typingSound;

    private Queue<DialogueLine> lines;
    public bool isDialogueActive = false;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        // --- PERBAIKAN 1: Cek Component yang sudah ada dulu! ---
        // Biar tidak double Audio Source di satu object
        if (uiAudioSource == null)
        {
            uiAudioSource = GetComponent<AudioSource>();
        }
        
        // Kalau masih kosong juga (gak ada di inspector & gak ada component), baru bikin baru
        if (uiAudioSource == null)
        {
            uiAudioSource = gameObject.AddComponent<AudioSource>();
            uiAudioSource.playOnAwake = false;
        }

        lines = new Queue<DialogueLine>();
    }

    void Start()
    {
        dialogeBoxPanel.SetActive(false);
    }

    void Update()
{
    // Kalau dialog TIDAK aktif, pastikan suara ketik mati
    if (!isDialogueActive)
    {
        ForceStopAudio();
        return;
    }

    // Shortcut Keyboard E
    if (Input.GetKeyDown(KeyCode.E))
    {
        DisplayNextLine();
    }
}

    public void StartDialogue(Conversation conversation)
    {
        isDialogueActive = true;
        OnDialogueStart?.Invoke(conversation);

        dialogeBoxPanel.SetActive(true);
        lines.Clear();

        foreach (DialogueLine line in conversation.dialogueLines)
        {
            // Filter baris kosong/spasi biar gak bikin bug "ngetik hantu"
            if (!string.IsNullOrWhiteSpace(line.sentence))
            {
                lines.Enqueue(line);
            }
        }

        DisplayNextLine();
    }

    public void DisplayNextLine()
    {
        // 1. Matikan semua proses ngetik sebelumnya
        StopAllCoroutines();
        
        // 2. Matikan Audio SEKARANG JUGA
        ForceStopAudio();

        // 3. Cek antrian
        if (lines.Count == 0)
        {
            EndDialogue();
            return;
        }

        DialogueLine currentLine = lines.Dequeue();
        
        // Cek ulang (Double Safety)
        if (string.IsNullOrWhiteSpace(currentLine.sentence))
        {
            DisplayNextLine(); // Skip recursive
            return;
        }

        StartCoroutine(TypeSentence(currentLine.sentence));
    }

    IEnumerator TypeSentence(string sentence)
    {
        dialogueText.text = "";
        
        // Nyalakan Audio hanya jika teks valid
        if (uiAudioSource != null && typingSound != null && sentence.Length > 0)
        {
            uiAudioSource.clip = typingSound;
            uiAudioSource.loop = true; 
            uiAudioSource.Play();      
        }

        foreach (char letter in sentence.ToCharArray())
        {
            dialogueText.text += letter;
            yield return new WaitForSeconds(0.02f);
        }

        // Kalimat selesai -> Matikan Audio
        ForceStopAudio();
    }

    public void EndDialogue()
    {
        StopAllCoroutines();
        ForceStopAudio(); // Panggil fungsi pemaksa mati

        OnDialogueEnd?.Invoke();
        isDialogueActive = false;

        dialogeBoxPanel.SetActive(false);
        Debug.Log("End of conversation");
    }

    // --- FUNGSI BARU: PEMAKSA AUDIO MATI ---
    private void ForceStopAudio()
    {
        if (uiAudioSource != null)
        {
            uiAudioSource.Stop();
            uiAudioSource.loop = false;
            uiAudioSource.clip = null; // Kosongkan clip biar yakin 100% gak bunyi
        }
    }
}