using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("UI Referensi")]
    public TextMeshProUGUI coinTextUI;         
    public GameObject victoryPanel;            
    public TextMeshProUGUI rewardMessageText;    
    public Image flagImage;                    

    [Header("Pengaturan Hadiah")]
    public Sprite[] flagSprites; 

    [Header("Referensi NPC (PENTING BUAT RESET)")]
    public NPCPosController npcPos1;
    public NPCPosController npcPos2;
    public NPCPosController npcPos3;

    [Header("Sistem Spawn (Checkpoint)")]
    public Transform pos1Spawn;
    public Transform pos2Spawn;
    public Transform pos3Spawn;

    [Header("Sistem Gelombang Musuh")]
    public GameObject enemyGroupPos1;
    public GameObject enemyGroupPos2;
    public GameObject enemyGroupPos3;

    // --- VARIABEL UNTUK HITUNG MUSUH (PENGGANTI WAVE MANAGER) ---
    private int totalMusuhSaatIni = 0;
    private int musuhMatiSaatIni = 0;
    private int posYangSedangAktif = 0;

    // Variable Level & Koin
    public int currentLevelIndex = 1; 
    [SerializeField] private int currentCoins = 0;
    public int koinSaatIni { get { return currentCoins; } }

    void Awake()
    {
        if (instance == null) instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        currentCoins = 0; 
        currentLevelIndex = 1;

        if (victoryPanel != null) victoryPanel.SetActive(false);
        UpdateCoinDisplay(); 
        
        // 1. SEMBUNYIKAN SEMUA MUSUH DI AWAL
        if(enemyGroupPos1) enemyGroupPos1.SetActive(false);
        if(enemyGroupPos2) enemyGroupPos2.SetActive(false);
        if(enemyGroupPos3) enemyGroupPos3.SetActive(false);
    }

    // --- BAGIAN 1: LOGIKA PROGRESS (NPC & MUSUH) ---

    // Dipanggil oleh NPC saat Kuis Selesai
    public void SelesaikanPos(int nomorPos)
    {
        posYangSedangAktif = nomorPos;
        musuhMatiSaatIni = 0; // Reset hitungan kill

        GameObject grupMusuhTarget = null;

        if (nomorPos == 1) grupMusuhTarget = enemyGroupPos1;
        else if (nomorPos == 2) grupMusuhTarget = enemyGroupPos2;
        else if (nomorPos == 3) grupMusuhTarget = enemyGroupPos3;

        if (grupMusuhTarget != null)
        {
            grupMusuhTarget.SetActive(true);
            // Hitung jumlah anak (musuh) di dalam grup ini
            totalMusuhSaatIni = grupMusuhTarget.transform.childCount;
            Debug.Log($"Pos {nomorPos} Selesai. Munculkan {totalMusuhSaatIni} Musuh!");
        }
        else
        {
            Debug.LogWarning("Enemy Group belum di-drag di Inspector GameManager!");
        }
    }

    // Dipanggil oleh EnemyHealth saat musuh mati
    public void LaporMusuhMati()
    {
        musuhMatiSaatIni++;
        Debug.Log($"Musuh Mati: {musuhMatiSaatIni} / {totalMusuhSaatIni}");

        // Cek apakah semua musuh di gelombang ini sudah mati?
        if (musuhMatiSaatIni >= totalMusuhSaatIni)
        {
            WaveSelesai();
        }
    }

    void WaveSelesai()
    {
        Debug.Log("SEMUA MUSUH MATI! Buka Pos Berikutnya.");
        if (Sc_soundManager.Instance != null) Sc_soundManager.Instance.PlaySound("Success");

        // Buka Pos Selanjutnya via PosManager
        if (PosManager.instance != null)
        {
            PosManager.instance.UnlockNextPos();
        }
    }

    public void SetCheckpointLevel(int levelBaru)
    {
        currentLevelIndex = levelBaru;
        Debug.Log("Checkpoint Level Update: " + currentLevelIndex);
    }

    // --- BAGIAN 2: LOGIKA KOIN ---

    public void TambahKoin(int amount)
    {
        currentCoins += amount;
        UpdateCoinDisplay();
    }

    public void KurangiKoin(int amount)
    {
        currentCoins -= amount;
        if (currentCoins < 0) currentCoins = 0;
        UpdateCoinDisplay();
    }

    public void UpdateCoinDisplay()
    {
        if (coinTextUI != null) coinTextUI.text = "Koin: " + currentCoins.ToString();
    }

    // --- BAGIAN 3: LOGIKA RESPAWN (SANGAT PENTING) ---

    public void RespawnPlayer(GameObject player)
    {
        StartCoroutine(RespawnRoutine(player));
    }

    IEnumerator RespawnRoutine(GameObject player)
    {
        yield return new WaitForSeconds(2f); // Tunggu animasi mati

        // 1. Reset Darah Player
        PlayerHealth pHealth = player.GetComponent<PlayerHealth>();
        if (pHealth != null) pHealth.ResetHealth();

        Transform targetSpawn = pos1Spawn;
        int resetCoinAmount = 0;

        // --- LEVEL 1 (BELUM LEWAT POS 1) ---
        if (currentLevelIndex == 1) 
        {
            targetSpawn = pos1Spawn;
            resetCoinAmount = 0;

            // Reset NPC biar bisa diajak ngomong lagi
            if (npcPos1 != null) npcPos1.ResetNPC();
            
            // Reset Musuh (Sembunyikan & Hidupkan Ulang)
            ResetEnemyGroup(enemyGroupPos1);

            // Kunci Pos 2 lagi
            if (PosManager.instance != null) PosManager.instance.LockPos(2);
        }
        
        // --- LEVEL 2 (SUDAH DI POS 2) ---
        else if (currentLevelIndex == 2)
        {
            targetSpawn = pos2Spawn;
            resetCoinAmount = 100;

            if (npcPos2 != null) npcPos2.ResetNPC();
            ResetEnemyGroup(enemyGroupPos2);
            if (PosManager.instance != null) PosManager.instance.LockPos(3);
        }

        // --- LEVEL 3 (SUDAH DI POS 3) ---
        else if (currentLevelIndex == 3)
        {
            targetSpawn = pos3Spawn;
            resetCoinAmount = 200;

            if (npcPos3 != null) npcPos3.ResetNPC();
            ResetEnemyGroup(enemyGroupPos3);
            // Kunci Pos 4 (jika ada)
            if (PosManager.instance != null) PosManager.instance.LockPos(4);
        }

        // 2. Pindahkan Player
        CharacterController cc = player.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;

        if (targetSpawn != null)
        {
            player.transform.position = targetSpawn.position;
            player.transform.rotation = targetSpawn.rotation;
        }

        if (cc != null) cc.enabled = true;

        // 3. Reset Koin
        currentCoins = resetCoinAmount;
        UpdateCoinDisplay();
        Debug.Log($"Respawn di Level {currentLevelIndex}. Koin Reset ke {resetCoinAmount}");
    }

    // Helper Function untuk Reset Grup Musuh
    void ResetEnemyGroup(GameObject group)
    {
        if (group != null)
        {
            group.SetActive(false); // Sembunyikan grup dulu
            
            // Loop semua anak (musuh) di dalam grup
            foreach(Transform child in group.transform)
            {
                // Pastikan object aktif
                child.gameObject.SetActive(true);
                
                // Reset darah musuh via script EnemyHealth
                EnemyHealth eHealth = child.GetComponent<EnemyHealth>();
                if(eHealth != null) eHealth.ResetEnemy();
            }
        }
    }

    // --- BAGIAN 4: HADIAH BENDERA (GIVE FLAG REWARD) ---
    public void GiveFlagReward()
    {
        if (flagSprites == null || flagSprites.Length == 0)
        {
            Debug.LogWarning("Flag Sprites kosong!");
        }
        else
        {
            // Ambil bendera index 0 (atau random)
            Sprite selectedFlag = flagSprites[0]; 
            if (flagImage != null)
            {
                flagImage.sprite = selectedFlag;
                flagImage.preserveAspect = true; 
            }
        }

        if (rewardMessageText != null)
        {
            rewardMessageText.text = $"Selamat!";
        }

        if (victoryPanel != null)
        {
            victoryPanel.SetActive(true);
            
            if (InteractionManager.instance != null) InteractionManager.instance.ShowCursor();
            else 
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
        }
    }
}