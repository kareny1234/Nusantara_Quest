using UnityEngine;

public class HowToPlayController : MonoBehaviour
{
    [Header("UI Panels")]
    public GameObject movementInstructionPanel; // Masukkan Canvas "Pergerakan Dasar" di sini

    [Header("Dialogue Data")]
    public Conversation welcomeConversation; // Masukkan file Dialog "Welcome" di sini

    void Start()
    {
        // 1. Saat Scene mulai, PASTIKAN Canvas WASD Nyala
        if (movementInstructionPanel != null)
        {
            movementInstructionPanel.SetActive(true);
        }

        // 2. JANGAN panggil StartDialogue di sini. Biarkan dia diam dulu.
    }

    // Fungsi ini dipasang di Tombol "LANJUT" pada Canvas WASD
    public void StartTutorialDialogue()
    {
        // 1. Matikan Canvas WASD
        if (movementInstructionPanel != null)
        {
            movementInstructionPanel.SetActive(false);
        }

        // 2. BARU panggil Dialog Manager (Suara ketik otomatis bunyi di sini)
        if (DialogueManager.Instance != null)
        {
            DialogueManager.Instance.StartDialogue(welcomeConversation);
        }
    }
}