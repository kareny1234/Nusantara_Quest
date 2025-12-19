using UnityEngine;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
    [Header("Panel Referensi")]
    public GameObject mainMenuPanel;
    public GameObject SettingsPanel;   // Perhatikan huruf kecil di depan (camelCase)
    public GameObject CreditsPanel;

    // Status Game (Perlu tahu apakah sedang pause atau di menu utama)

    // --- FUNGSI HELPER (Jantungnya Animasi Pop Up) ---
    private void OpenPanel(GameObject panel)
    {
        // Cek apakah panel punya script UIPopUpEffect?
        UiPopUpEffect effect = panel.GetComponent<UiPopUpEffect>();
        
        if (effect != null)
        {
            effect.Open(); // Panggil animasi iTween
        }
        else
        {
            // Fallback: Kalau lupa pasang script, tetap aktifkan biasa
            panel.SetActive(true); 
        }
    }

    private void ClosePanel(GameObject panel)
    {
        UiPopUpEffect effect = panel.GetComponent<UiPopUpEffect>();
        
        if (effect != null)
        {
            effect.Close(); // Panggil animasi iTween
        }
        else
        {
            panel.SetActive(false);
        }
    }

    // --- FUNGSI NAVIGASI TOMBOL ---

    public void ShowOptionsFromMenu()
    {
        // Matikan Main Menu (biasa aja gapapa, atau mau dianimasiin juga boleh)
        if(mainMenuPanel != null) mainMenuPanel.SetActive(false);
        
        // Munculkan Options dengan efek Pop Up
        OpenPanel(SettingsPanel);
    }

    public void ShowCredits()
    {
        if(mainMenuPanel != null) mainMenuPanel.SetActive(false);
        OpenPanel(CreditsPanel);
    }


    public void HideOptions()
    {
        // Tutup panel Options dengan animasi
        ClosePanel(SettingsPanel);

    }

    public void HideCredits()
    {
        ClosePanel(CreditsPanel);
        if(mainMenuPanel != null) mainMenuPanel.SetActive(true);
    }

    // Fungsi Exit Game
    public void QuitGame()
    {
        Debug.Log("Keluar Game");
        Application.Quit();
    }
}