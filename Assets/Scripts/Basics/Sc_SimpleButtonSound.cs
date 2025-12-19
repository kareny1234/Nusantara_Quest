using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(AudioSource))]
public class Sc_SimpleButtonSound : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler
{
    [Header("Pilih File Suara")]
    [SerializeField] private AudioClip soundClick;
    [SerializeField] private AudioClip soundHover;
    [Range(0f, 1f)] [SerializeField] private float volume = 1f;

    private AudioSource source;

    void Awake()
    {
        source = GetComponent<AudioSource>();
        source.playOnAwake = false;
        source.loop = false;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (soundClick != null)
        {
            // Panggil fungsi buatan kita sendiri (PlayClip2D)
            // Ini akan membuat suara terdengar JELAS (Full Volume) walaupun panel mati
            PlayClip2D(soundClick, volume);
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (soundHover != null)
        {
            // Kalau hover pake speaker biasa aja (karena tombol gak hilang)
            source.PlayOneShot(soundHover, volume);
        }
    }

    // --- FUNGSI RAHASIA BIAR SUARA KENCANG ---
    void PlayClip2D(AudioClip clip, float volume)
    {
        // 1. Bikin GameObject baru (Speaker Hantu)
        GameObject tempGO = new GameObject("TempAudio_UI");
        
        // 2. Tambahin komponen AudioSource
        AudioSource tempSource = tempGO.AddComponent<AudioSource>();
        
        // 3. Setting biar suaranya 2D (Gak peduli jarak/posisi) -> INI KUNCINYA
        tempSource.clip = clip;
        tempSource.volume = volume;
        tempSource.spatialBlend = 0f; // 0 = 2D (Keras), 1 = 3D (Tergantung Jarak)
        
        // 4. Mainkan
        tempSource.Play();
        
        // 5. Hancurkan speaker hantu setelah lagunya selesai
        Destroy(tempGO, clip.length);
    }
}