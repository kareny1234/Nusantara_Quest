using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class CoinDisplayManager : MonoBehaviour
{
    // ✨ SINGLETON
    public static CoinDisplayManager instance;

    [Header("UI References")]
    public TextMeshProUGUI coinText;
    public GameObject rewardPanel;
    public TextMeshProUGUI rewardMessageText;

    [Header("Reward Settings")]
    public int coinsRequiredForFlag = 400;
    public string[] countryFlags = { "Indonesia", "Jepang", "Korea", "Amerika", "Inggris" };

    private bool hasReceivedFlag = false;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        // Setup initial UI state
        if (rewardPanel != null)
            rewardPanel.SetActive(false);

        // Load flag status (only affects main game logic)
        hasReceivedFlag = PlayerPrefs.GetInt("hasReceivedFlag", 0) == 1;

        UpdateCoinDisplay();
    }

    void UpdateCoinDisplay()
    {
        if (coinText == null) return;

        // 1. SPECIAL CASE: HOW TO PLAY SCENE
        if (IsHowToPlayScene())
        {
            // Force display to 0 and EXIT function immediately
            // This prevents loading real coins or checking for rewards
            coinText.text = "Coin: 0";
            return;
        }

        // 2. NORMAL GAMEPLAY LOGIC
        int currentCoins = PlayerPrefs.GetInt("coins", 0);
        coinText.text = "Koin: " + currentCoins.ToString();

        // Check rewards only in normal gameplay
        CheckForReward(currentCoins);
    }

    // Helper to check scene name
    private bool IsHowToPlayScene()
    {
        return SceneManager.GetActiveScene().name == "HowToPlay";
    }

    void CheckForReward(int currentCoins)
    {
        if (currentCoins >= coinsRequiredForFlag && !hasReceivedFlag)
        {
            GiveRandomFlag();
        }
    }

    void GiveRandomFlag()
    {
        string randomFlag = countryFlags[Random.Range(0, countryFlags.Length)];

        PlayerPrefs.SetString("receivedFlag", randomFlag);
        PlayerPrefs.SetInt("hasReceivedFlag", 1);
        PlayerPrefs.Save();

        hasReceivedFlag = true;

        ShowRewardPopup(randomFlag);
        Debug.Log("Selamat! Anda mendapat bendera: " + randomFlag);
    }

    void ShowRewardPopup(string flagName)
    {
        // Safety check: Don't show popup in HowToPlay
        if (IsHowToPlayScene()) return;

        if (rewardPanel != null)
        {
            rewardPanel.SetActive(true);

            if (rewardMessageText != null)
            {
                rewardMessageText.text = $"🎉 Selamat! 🎉\n\nAnda telah mendapatkan\nBendera {flagName}!";
            }

            Invoke("CloseRewardPopup", 3f);
        }
    }

    public void CloseRewardPopup()
    {
        if (rewardPanel != null)
            rewardPanel.SetActive(false);
    }

    public void RefreshCoins()
    {
        UpdateCoinDisplay();
    }

    public string GetReceivedFlag()
    {
        return PlayerPrefs.GetString("receivedFlag", "Belum ada");
    }

    public void ResetReward()
    {
        PlayerPrefs.DeleteKey("hasReceivedFlag");
        PlayerPrefs.DeleteKey("receivedFlag");
        hasReceivedFlag = false;
        PlayerPrefs.Save();
        Debug.Log("Hadiah direset!");
    }
}