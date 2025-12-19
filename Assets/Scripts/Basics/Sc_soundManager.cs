using UnityEngine;

public class Sc_soundManager : MonoBehaviour
{
    public static Sc_soundManager Instance;

    [Header("Audio Sources")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("Libraries")]
    [SerializeField] private Sc_soundLibrary sfxLibrary;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        if (musicSource != null && !musicSource.isPlaying)
        {
            musicSource.loop = true;
            musicSource.Play();
        }
    }

    public void PlaySound(string soundName)
    {
        if (sfxLibrary == null || sfxSource == null) return;

        AudioClip clip = sfxLibrary.GetClipFromName(soundName);
        if (clip != null)
            sfxSource.PlayOneShot(clip);
    }
}
