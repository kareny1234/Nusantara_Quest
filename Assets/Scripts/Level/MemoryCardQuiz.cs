using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

public class MemoryCardQuiz : BaseQuizLogic
{
    [Header("Data & Pengaturan")]
    public MemoryCardData gameData;

    [Header("Referensi UI")]
    public GameObject memoryCardPanel;
    public List<Button> cardButtons; 

    [Header("AUDIO SETTINGS (Langsung Drag Disini)")] // ✨ BAGIAN AUDIO BARU
    public AudioSource sfxAudioSource; // Drag AudioSource (atau biarkan kosong)
    public AudioClip soundHighlight;   // Suara saat kartu nyala kuning (Sequence)
    public AudioClip soundClickBenar;  // Suara saat player klik tombol dan benar
    public AudioClip soundSalah;       // Suara saat player klik salah (Tetot)

    [Header("Visual")]
    public Color normalColor = Color.white;
    public Color highlightColor = Color.yellow;

    // Variabel internal permainan
    private List<int> correctSequence = new List<int>();
    private int playerInputIndex = 0;
    private bool isPlayerTurn = false;

    void Start()
    {
        // ✨ SETUP AUDIO OTOMATIS
        if (sfxAudioSource == null)
        {
            sfxAudioSource = gameObject.AddComponent<AudioSource>();
            sfxAudioSource.playOnAwake = false;
        }
    }

    public override void StartQuiz()
    {
        memoryCardPanel.SetActive(true);
        InteractionManager.instance.ShowCursor();

        // Atur semua tombol agar bisa diklik dan memanggil fungsi
        for (int i = 0; i < cardButtons.Count; i++)
        {
            int index = i; 
            cardButtons[i].onClick.RemoveAllListeners();
            cardButtons[i].onClick.AddListener(() => OnCardClicked(index));
        }

        StartCoroutine(StartNewGame());
    }

    IEnumerator StartNewGame()
    {
        correctSequence.Clear();
        playerInputIndex = 0;
        yield return new WaitForSeconds(1f); 
        StartNextRound();
    }

    void StartNextRound()
    {
        isPlayerTurn = false;
        correctSequence.Add(Random.Range(0, cardButtons.Count));
        StartCoroutine(PlaySequence());
    }

    IEnumerator PlaySequence()
    {
        // Matikan interaksi saat urutan dimainkan
        foreach (Button btn in cardButtons) btn.interactable = false;

        yield return new WaitForSeconds(0.5f);

        // Mainkan urutan kartu yang menyala
        foreach (int index in correctSequence)
        {
            // ✨ 1. MAININ SUARA "HIGHLIGHT" (Saat Kuning)
            if (sfxAudioSource != null && soundHighlight != null)
                sfxAudioSource.PlayOneShot(soundHighlight);

            cardButtons[index].GetComponent<Image>().color = highlightColor;
            yield return new WaitForSeconds(gameData.timeBetweenFlashes);
            
            cardButtons[index].GetComponent<Image>().color = normalColor;
            yield return new WaitForSeconds(0.2f);
        }

        // Aktifkan kembali interaksi untuk giliran pemain
        foreach (Button btn in cardButtons) btn.interactable = true;
        isPlayerTurn = true;
        playerInputIndex = 0; 
    }

    void OnCardClicked(int index)
    {
        if (!isPlayerTurn) return;

        // Cek apakah pemain menekan kartu yang benar
        if (index == correctSequence[playerInputIndex])
        {
            // ✨ 2. MAININ SUARA "BENAR" (Saat Klik)
            if (sfxAudioSource != null && soundClickBenar != null)
                sfxAudioSource.PlayOneShot(soundClickBenar);

            playerInputIndex++;
            
            // Cek apakah pemain sudah menyelesaikan urutan di ronde ini
            if (playerInputIndex >= correctSequence.Count)
            {
                if (correctSequence.Count >= gameData.sequenceToWin)
                {
                    memoryCardPanel.SetActive(false);
                    InteractionManager.instance.HandleQuizSuccess();
                }
                else
                {
                    StartNextRound();
                }
            }
        }
        else
        {
            // ✨ 3. MAININ SUARA "SALAH" (Saat Gagal)
            if (sfxAudioSource != null && soundSalah != null)
                sfxAudioSource.PlayOneShot(soundSalah);

            memoryCardPanel.SetActive(false);
            InteractionManager.instance.HandleQuizFailure("Urutan salah!");
        }
    }
}