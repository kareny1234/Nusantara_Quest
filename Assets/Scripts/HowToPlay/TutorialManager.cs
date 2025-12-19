using System;
using UnityEngine;

public class TutorialManager : MonoBehaviour
{
    public static TutorialManager Instance { get; private set; }

    [Header("Dialogue Assets")]
    public Conversation welcomeMessage;
    public Conversation objectiveMessage;
    public Conversation completionMessage;

    [Header("UI References")]
    [Tooltip("Drag Canvas/Panel Instruksi WASD ke sini")]
    public GameObject instructionCanvas; // <-- Tambahan: Referensi ke Canvas WASD

    [Tooltip("Drag tombol NextButton dari Canvas ke sini")]
    public GameObject nextButton; 
    public GameObject tutorialDialogCloseButton; 

    [Header("Object References")]
    public Transform playerTransform;
    public Transform destinationPoint;
    public Sc_Camera mainCameraController; 

    private enum TutorialPhase { None, Welcome, Objective, Completion, Finished }
    private TutorialPhase currentPhase = TutorialPhase.None;

    void Awake()
    {
        if (Instance == null) { Instance = this; }
        else { Destroy(gameObject); }
    }

    void Start()
    {
        if (nextButton != null) nextButton.SetActive(false);
        
        DialogueManager.OnDialogueEnd += OnDialogueEnd;

        // --- PERUBAHAN DI SINI ---
        // 1. Jangan langsung StartTutorialSequence().
        // 2. Pastikan Canvas WASD muncul duluan.
        if (instructionCanvas != null)
        {
            instructionCanvas.SetActive(true);
            
            // Pastikan kursor muncul biar bisa klik tombol "Lanjut"
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            
            // Matikan kamera/gerakan dulu pas baca instruksi WASD
            if (mainCameraController != null) mainCameraController.enabled = false;
        }
        else
        {
            // Fallback kalau lupa masukin canvas, langsung mulai aja biar ga error
            StartTutorialSequence();
        }
    }

    void OnDestroy()
    {
        DialogueManager.OnDialogueEnd -= OnDialogueEnd;
    }

    // --- FUNGSI BARU UNTUK TOMBOL "LANJUT" ---
    // Pasang fungsi ini di Button "Lanjut" / "OK" pada Canvas WASD
    public void CloseInstructionAndStart()
    {
        Debug.Log("Instruction acknowledged, starting tutorial.");
        if (instructionCanvas != null)
        {
            instructionCanvas.SetActive(false); // Tutup Canvas WASD
        }

        StartTutorialSequence(); // Baru mulai dialog
    }

    private void StartTutorialSequence()
    {
        // Phase 1: Welcome
        currentPhase = TutorialPhase.Welcome;
        ToggleControl(false); // Matikan gerak player/kamera saat dialog
        DialogueManager.Instance.StartDialogue(welcomeMessage);
    }

    private void OnDialogueEnd()
    {
        switch (currentPhase)
        {
            case TutorialPhase.Welcome:
                currentPhase = TutorialPhase.Objective;
                DialogueManager.Instance.StartDialogue(objectiveMessage);
                break;

            case TutorialPhase.Objective:
                ToggleControl(true); // Izinkan gerak
                Debug.Log("Player is now free to move to objective.");
                break;

            case TutorialPhase.Completion:
                currentPhase = TutorialPhase.Finished;
                ToggleControl(true);
                MovePlayerToDestination();
                break;
        }
    }

    public void PlayerReachedObjective()
    {
        if (currentPhase == TutorialPhase.Objective)
        {
            Debug.Log("Player reached objective!");
            currentPhase = TutorialPhase.Completion;
            ToggleControl(false);
            DialogueManager.Instance.StartDialogue(completionMessage);
        }
    }

    private void MovePlayerToDestination()
    {
        if (playerTransform != null && destinationPoint != null)
        {
            CharacterController cc = playerTransform.GetComponent<CharacterController>();
            if (cc != null) cc.enabled = false;

            playerTransform.position = destinationPoint.position;
            playerTransform.rotation = destinationPoint.rotation;

            if (cc != null) cc.enabled = true;
        }
    }

    private void ToggleControl(bool isActive)
    {
        if (isActive)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            if (mainCameraController != null) mainCameraController.enabled = true;
        }
        else
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            if (mainCameraController != null) mainCameraController.enabled = false;
        }
    }
}