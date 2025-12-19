using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Sc_paragraphHandler : MonoBehaviour
{
    [Header("Navigasi")]
    [SerializeField] public string nextScene;

    [Header("UI References")]
    public TextMeshProUGUI paragraphText;
    public GameObject pressSpaceHint;

    [Header("Konten Cerita")]
    [TextArea(3, 10)] public string[] paragraphs;

    [Header("Pengaturan Mengetik")]
    public float typingSpeed = 0.04f;

    [Header("AUDIO SETTINGS (Drag Suara Disini)")]
    public AudioSource audioSource;
    public AudioClip typingSound; // Masukkan file suara ngetik panjang kamu disini
    public AudioClip inputSound;  // Suara "Klik" saat spasi

    // Internal State
    private int currParagraphIdx = 0;
    private bool isTyping = false;
    private Coroutine typingCoroutine;

    void Start()
    {
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
        }

        if (paragraphs.Length > 0)
        {
            typingCoroutine = StartCoroutine(TypeParagraph(paragraphs[currParagraphIdx]));
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            // Bunyi Klik Spasi
            if (audioSource != null && inputSound != null)
            {
                audioSource.PlayOneShot(inputSound);
            }

            if (isTyping)
            {
                FinishTypingImmediately();
            }
            else
            {
                DisplayNextParagraph();
            }
        }
    }

    private void DisplayNextParagraph()
    {
        currParagraphIdx++;

        if (currParagraphIdx < paragraphs.Length)
        {
            typingCoroutine = StartCoroutine(TypeParagraph(paragraphs[currParagraphIdx]));
        }
        else
        {
            Debug.Log("End of intro. Moving to next scene: " + nextScene);
            SceneManager.LoadScene(nextScene);
        }
    }

    IEnumerator TypeParagraph(string text)
    {
        isTyping = true;
        paragraphText.text = "";
        if (pressSpaceHint != null) pressSpaceHint.SetActive(false);

        // 1. NYALAKAN AUDIO LOOP (Start Engine)
        if (audioSource != null && typingSound != null)
        {
            audioSource.clip = typingSound;
            audioSource.loop = true; // Biar muter terus selama ngetik
            audioSource.pitch = 1f;
            audioSource.Play();
        }

        foreach (char letter in text.ToCharArray())
        {
            paragraphText.text += letter;

            yield return new WaitForSeconds(typingSpeed);
        }

        // 2. MATIKAN AUDIO (Stop Engine) saat selesai normal
        StopTypingSound();

        isTyping = false;
        if (pressSpaceHint != null) pressSpaceHint.SetActive(true);
    }

    void FinishTypingImmediately()
    {
        if (typingCoroutine != null) StopCoroutine(typingCoroutine);

        // 3. MATIKAN AUDIO (Stop Engine) saat di-skip paksa
        StopTypingSound();

        isTyping = false;
        paragraphText.text = paragraphs[currParagraphIdx];

        if (pressSpaceHint != null) pressSpaceHint.SetActive(true);
    }

    // Helper biar kodingan rapi
    void StopTypingSound()
    {
        if (audioSource != null)
        {
            // Cek dulu apakah yang lagi main itu suara ngetik? 
            // Biar gak mutus suara "Klik" spasi kalau kebetulan bebarengan
            if (audioSource.clip == typingSound)
            {
                audioSource.Stop();
                audioSource.loop = false; // Matikan loop biar aman
            }
        }
    }
}