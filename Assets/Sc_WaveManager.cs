using UnityEngine;

public class Sc_WaveManager : MonoBehaviour
{
    public int totalEnemies = 3; 
    private int deadCount = 0;

    // Tambahkan referensi ke Logic Pos berikutnya kalau mau direct, 
    // atau panggil PosManager (lebih rapi pakai PosManager)

    public void OneEnemyDown()
    {
        deadCount++;
        
        if (deadCount >= totalEnemies)
        {
            Debug.Log("Semua musuh mati! Membuka Pos Selanjutnya.");
            
            // --- DISINI BARU KITA BUKA POS BERIKUTNYA ---
            if (PosManager.instance != null) 
            {
                PosManager.instance.UnlockNextPos(); 
            }
            
            if (Sc_soundManager.Instance != null) 
                Sc_soundManager.Instance.PlaySound("Success"); 
        }
    }

    // Fungsi Reset Musuh (Dipanggil pas Player Mati)
    public void ResetWave()
    {
        deadCount = 0;
        // Logic untuk menghidupkan kembali musuh ada di GameManager (SetActive True/False)
    }
}