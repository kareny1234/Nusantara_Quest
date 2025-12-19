using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class QuizManager : BaseQuizLogic
{
    public static QuizManager Instance;

    [Header("UI References")]
    public GameObject quizPanel;
    public TextMeshProUGUI questionText;
    public TextMeshProUGUI timerText;
    public Button[] optionButtons;

    [Header("AUDIO SETTINGS (Langsung Drag Disini)")]
    public AudioSource sfxAudioSource; // Drag komponen Audio Source disini
    public AudioClip soundBenar;       // Drag file suara CLING disini
    public AudioClip soundSalah;       // Drag file suara TETOT disini

    [System.Serializable]
    public class Question
    {
        public string question;
        public string[] options;
        public int correctAnswerIndex;
    }

    [Header("Question List")]
    public List<Question> questions;
    private int currentQuestionIndex = 0;

    [Header("Timer Settings")]
    public float timePerQuestion = 15f;
    private float currentTime;
    private bool isCountingDown = false;

    [Header("Feedback Colors")]
    public Color correctColor = Color.green;
    public Color wrongColor = Color.red;
    public Color defaultColor = Color.white;

    void Start()
    {
        if (quizPanel != null)
        {
            quizPanel.SetActive(false);
        }

        // AUTO-FIX: Kalau lupa pasang Audio Source di Inspector, kita bikin sendiri
        if (sfxAudioSource == null)
        {
            sfxAudioSource = gameObject.AddComponent<AudioSource>();
            sfxAudioSource.playOnAwake = false; // Biar ga bunyi pas mulai
            sfxAudioSource.spatialBlend = 0;    // 2D Sound (biar kedengeran jelas)
        }
    }

    void Update()
    {
        if (isCountingDown)
        {
            currentTime -= Time.deltaTime;

            if (timerText != null)
            {
                timerText.text = Mathf.CeilToInt(currentTime).ToString();
            }

            if (currentTime <= 0)
            {
                isCountingDown = false;
                
                // MAININ SUARA SALAH (WAKTU HABIS)
                if (sfxAudioSource != null && soundSalah != null)
                    sfxAudioSource.PlayOneShot(soundSalah);

                CompleteQuiz(false, "⏰ Waktu habis! Coba lagi.");
            }
        }
    }

    public override void StartQuiz()
    {
        Debug.Log("✅ Memulai Kuis Pilihan Ganda!");
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        quizPanel.SetActive(true);
        currentQuestionIndex = 0;
        DisplayNextQuestion();
    }

    void DisplayNextQuestion()
    {
        if (currentQuestionIndex >= questions.Count)
        {
            CompleteQuiz(true, "Selamat!");
            return;
        }

        Question q = questions[currentQuestionIndex];
        questionText.text = q.question;

        for (int i = 0; i < optionButtons.Length; i++)
        {
            optionButtons[i].GetComponentInChildren<TextMeshProUGUI>().text = q.options[i];
            optionButtons[i].onClick.RemoveAllListeners();
            int index = i;
            optionButtons[i].onClick.AddListener(() => OnAnswerSelected(index));
            optionButtons[i].image.color = defaultColor;
            optionButtons[i].interactable = true;
        }

        currentTime = timePerQuestion;
        isCountingDown = true;
    }

    void OnAnswerSelected(int index)
    {
        if (!isCountingDown) return;

        isCountingDown = false;
        foreach (var btn in optionButtons)
        {
            btn.interactable = false;
        }

        Question q = questions[currentQuestionIndex];
        bool isCorrect = (index == q.correctAnswerIndex);

        if (isCorrect)
        {
            // --- AUDIO BENAR (CLING) ---
            if (sfxAudioSource != null && soundBenar != null)
            {
                sfxAudioSource.PlayOneShot(soundBenar);
            }
            // ---------------------------

            optionButtons[index].image.color = correctColor;
            currentQuestionIndex++;
            Invoke(nameof(DisplayNextQuestion), 1.2f);
        }
        else
        {
            // --- AUDIO SALAH (TETOT) ---
            if (sfxAudioSource != null && soundSalah != null)
            {
                sfxAudioSource.PlayOneShot(soundSalah);
            }
            // ---------------------------

            optionButtons[index].image.color = wrongColor;
            Invoke(nameof(FailQuiz), 1.2f);
        }
    }

    void FailQuiz()
    {
        CompleteQuiz(false, "Jawaban salah! Coba lagi.");
    }

    void CompleteQuiz(bool success, string reason)
    {
        isCountingDown = false;
        quizPanel.SetActive(false);

        if (success)
        {
            OnQuizSuccess();
        }
        else
        {
            OnQuizFailed(reason);
        }
    }
}