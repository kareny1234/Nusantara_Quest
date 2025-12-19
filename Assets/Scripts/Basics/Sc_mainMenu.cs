using UnityEngine;
using UnityEngine.SceneManagement;

public class Sc_mainMenu : MonoBehaviour
{
    [Header("Panel Referensi")]
    public GameObject mainMenuPanel; // Tetap butuh ini untuk referensi, tapi gak akan kita matikan
    public GameObject optionsPanel;
    public GameObject creditsPanel;
    public GameObject howToPlayButton; // Ini opsional, kalau mau dihide boleh

    // --- FUNGSI HELPER ANIMASI ---
    private void OpenPanel(GameObject panel)
    {
        UiPopUpEffect effect = panel.GetComponent<UiPopUpEffect>();
        if (effect != null)
        {
            effect.Open(); 
        }
        else
        {
            panel.SetActive(true);
        }
    }

    private void ClosePanel(GameObject panel)
    {
        UiPopUpEffect effect = panel.GetComponent<UiPopUpEffect>();
        if (effect != null)
        {
            effect.Close();
        }
        else
        {
            panel.SetActive(false);
        }
    }
    // -----------------------------

    public void Play()
    {
        if(Sc_soundManager.Instance != null) Sc_soundManager.Instance.PlaySound("Play");
        SceneManager.LoadScene("Introduction");
    }

    public void Quit()
    {
        if(Sc_soundManager.Instance != null) Sc_soundManager.Instance.PlaySound("Quit");
        Application.Quit();
    }

    public void HowToPlay()
    {
        if(Sc_soundManager.Instance != null) Sc_soundManager.Instance.PlaySound("HowToPlay");
        SceneManager.LoadScene("HowToPlay");
    }

    // === BAGIAN YANG DIUBAH ===

    public void ShowOptions()
    {
        if(Sc_soundManager.Instance != null) Sc_soundManager.Instance.PlaySound("Settings");

        // HAPUS BARIS INI: mainMenuPanel.SetActive(false); 
        // Biarkan Main Menu tetap nyala di background!
        
        OpenPanel(optionsPanel);
    }

    public void HideOptions()
    {
        if(Sc_soundManager.Instance != null) Sc_soundManager.Instance.PlaySound("Settings");

        ClosePanel(optionsPanel);
        
        // HAPUS BARIS INI: mainMenuPanel.SetActive(true);
        // Karena dia memang tidak pernah mati.
    }

    public void ShowCredits()
    {
        if(Sc_soundManager.Instance != null) Sc_soundManager.Instance.PlaySound("Credits");

        // HAPUS BARIS INI: mainMenuPanel.SetActive(false);
        
        OpenPanel(creditsPanel);
    }

    public void HideCredits()
    {
        if(Sc_soundManager.Instance != null) Sc_soundManager.Instance.PlaySound("Credits");

        ClosePanel(creditsPanel);
        
        // HAPUS BARIS INI: mainMenuPanel.SetActive(true);
    }
}