using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections; 

public class GamePos2 : BaseQuizLogic
{
    [Header("UI Panel")]
    public GameObject miniGamePanel;

    public Button submitButton;
    public TMP_InputField answerInput;
    public RawImage questionImage;
    public TextMeshProUGUI timerText;

    [Header("AUDIO SETTINGS (Langsung Drag Disini)")] // ✨ BAGIAN AUDIO
    public AudioSource sfxAudioSource; // Drag komponen Audio Source disini (boleh kosong, nanti dibuat otomatis)
    public AudioClip soundBenar;       // Drag file suara CLING disini
    public AudioClip soundSalah;       // Drag file suara TETOT disini

    [System.Serializable]
    public class Question { public Texture image; public string correctAnswer; }
    public Question[] questions;

    public float timePerQuestion = 20f;
    private float currentTime;
    private bool isPlaying = false;
    private int currentIndex = 0;

    [Header("Feedback Colors")]
    public Color correctColor = Color.green;
    public Color wrongColor = Color.red;
    public Color defaultInputColor = Color.white; 
    public float feedbackDelay = 1.0f; 

    void Start()
    {
        miniGamePanel.SetActive(false);
        if (submitButton != null) submitButton.onClick.AddListener(OnSubmit);
        answerInput.onEndEdit.AddListener(OnInputEndEdit); 

        // ✨ SETUP AUDIO OTOMATIS
        // Kalau lupa pasang Audio Source di Inspector, script ini bikin sendiri
        if (sfxAudioSource == null)
        {
            sfxAudioSource = gameObject.AddComponent<AudioSource>();
            sfxAudioSource.playOnAwake = false;
            sfxAudioSource.spatialBlend = 0; // 2D Sound biar jelas
        }
    }

    public override void StartQuiz()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        currentIndex = 0;
        miniGamePanel.SetActive(true);
        isPlaying = true;
        ShowQuestion();
    }

    void OnInputEndEdit(string text)
    {
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
        {
            OnSubmit();
        }
    }

    void OnSubmit()
    {
        if (!isPlaying) return; 

        isPlaying = false;
        answerInput.interactable = false;
        submitButton.interactable = false;
        
        string playerAnswer = answerInput.text.Trim().ToLower();
        string correctAnswer = questions[currentIndex].correctAnswer.Trim().ToLower();

        Debug.Log($"Player mengetik: [{playerAnswer}]");
        Debug.Log($"Jawaban benar seharusnya: [{correctAnswer}]");

        if (playerAnswer == correctAnswer)
        {
            Debug.Log("Hasil: BENAR!");
            StartCoroutine(CorrectAnswerFeedback()); 
        }
        else
        {
            Debug.Log("Hasil: SALAH!");
            StartCoroutine(WrongAnswerFeedback()); 
        }
    }

    // ✨ UPDATE: Tambah Audio Benar disini
    IEnumerator CorrectAnswerFeedback()
    {
        // Mainkan Suara CLING
        if (sfxAudioSource != null && soundBenar != null)
            sfxAudioSource.PlayOneShot(soundBenar);

        answerInput.image.color = correctColor; 
        yield return new WaitForSeconds(feedbackDelay); 

        answerInput.image.color = defaultInputColor; 
        answerInput.interactable = true; 
        submitButton.interactable = true; 

        currentIndex++;
        if (currentIndex >= questions.Length)
        {
            EndMiniGame(true); 
        }
        else
        {
            ShowQuestion(); 
            isPlaying = true; 
        }
    }

    // ✨ UPDATE: Tambah Audio Salah disini
    IEnumerator WrongAnswerFeedback()
    {
        // Mainkan Suara TETOT
        if (sfxAudioSource != null && soundSalah != null)
            sfxAudioSource.PlayOneShot(soundSalah);

        answerInput.image.color = wrongColor; 
        yield return new WaitForSeconds(feedbackDelay); 

        EndMiniGame(false); 
    }

    void EndMiniGame(bool success)
    {
        isPlaying = false;
        miniGamePanel.SetActive(false);
        
        answerInput.interactable = true;
        submitButton.interactable = true;
        answerInput.image.color = defaultInputColor;

        if (success)
        {
            OnQuizSuccess();
        }
        else
        {
            OnQuizFailed("❌ Jawaban salah! Coba lagi dari awal pos.");
        }
    }

    void Update()
    {
        if (!isPlaying) return; 
        currentTime -= Time.deltaTime;
        if (timerText != null) 
        {
            timerText.text = Mathf.CeilToInt(currentTime).ToString();
        }
        if (currentTime <= 0)
        {
            // ✨ UPDATE: Tambah Audio Salah saat Waktu Habis
            if (sfxAudioSource != null && soundSalah != null)
                sfxAudioSource.PlayOneShot(soundSalah);

            EndMiniGame(false);
        }
    }

    void ShowQuestion()
    {
        questionImage.texture = questions[currentIndex].image;
        answerInput.text = ""; 
        answerInput.ActivateInputField(); 
        currentTime = timePerQuestion;
        isPlaying = true; 
    }
}