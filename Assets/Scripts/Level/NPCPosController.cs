using UnityEngine;

[RequireComponent(typeof(SphereCollider))]
[RequireComponent(typeof(BaseQuizLogic))] 
public class NPCPosController : MonoBehaviour
{
    [Header("Data & Status")]
    public DialogueData dialogAwal;
    public bool isPosSelesai = false;
    public GameObject tandaSelesai;

    [Header("Pengaturan Animasi & Rotasi")]
    public float lookSpeed = 5f; 

    [Header("Pengaturan Khusus")] 
    public bool skipPreQuizPanel = false;

    // ✨ BARU: Identitas Pos ini (Diisi lewat Inspector)
    [Header("Identitas Pos (PENTING)")]
    [Tooltip("Isi 1 jika NPC ini ada di Pos 1, isi 2 jika di Pos 2, dst.")]
    public int nomorPos = 1; 

    // Variabel internal
    private bool playerInRange = false;
    private bool hasInteracted = false;
    private BaseQuizLogic quizLogic;
    private Animator anim;
    private Transform player;
    private bool isTalking = false;

    void Awake()
    {
        GetComponent<SphereCollider>().isTrigger = true;
        quizLogic = GetComponent<BaseQuizLogic>();
        anim = GetComponent<Animator>(); 
    }

    void Start()
    {
        if (tandaSelesai != null) tandaSelesai.SetActive(false);
    }

    void Update()
    {
        if (playerInRange && player != null && !isPosSelesai)
        {
            Vector3 direction = (player.position - transform.position).normalized;
            direction.y = 0; 
            if (direction.magnitude > 0.1f)
            {
                Quaternion lookRotation = Quaternion.LookRotation(direction);
                transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * lookSpeed);
            }
        }

        // Logika saat tekan 'E'
        if (playerInRange && Input.GetKeyDown(KeyCode.E) && !hasInteracted && !InteractionManager.instance.isInteracting)
        {
            hasInteracted = true;
            InteractionManager.instance.HideInteractPrompt();
            InteractionManager.instance.StartInteraction(this);

            // ✨ LOGIKA NEBENG CHECKPOINT DI SINI ✨
            // Saat player ngajak ngobrol, otomatis checkpoint ter-update ke lokasi NPC ini
            if (GameManager.instance != null)
            {
                GameManager.instance.SetCheckpointLevel(nomorPos);
                Debug.Log($"Checkpoint tersimpan di NPC Pos {nomorPos}");
            }

            isTalking = true;
            if (anim != null) anim.SetBool("isTalk", true);
        }

        if (isTalking && !InteractionManager.instance.isInteracting)
        {
            isTalking = false;
            if (anim != null) anim.SetBool("isTalk", false);
        }
    }

    public void JalankanKuis()
    {
        if (quizLogic != null)
        {
            quizLogic.StartQuiz();
        }
        else
        {
            Debug.LogError($"Tidak ada script kuis (turunan BaseQuizLogic) pada {gameObject.name}!");
        }
    }
    
    public void SelesaikanPos()
    {
        if (isPosSelesai) return;

        isPosSelesai = true;
        if (tandaSelesai != null) tandaSelesai.SetActive(true);
        
        // --- PERBAIKAN: HAPUS/KOMENTAR BARIS INI ---
        // PosManager.instance.UnlockNextPos(); <--- JANGAN BUKA POS BERIKUTNYA DULU!
        // -------------------------------------------
        
        // Biarkan GameManager yang memunculkan MUSUH
        if (GameManager.instance != null)
        {
            GameManager.instance.SelesaikanPos(nomorPos);
        }
    }

    public void ResetNPC()
    {
        isPosSelesai = false;
        hasInteracted = false;
        if (tandaSelesai != null) tandaSelesai.SetActive(false);
        // Reset animasi atau collider jika perlu
        Debug.Log("NPC " + gameObject.name + " di-reset!");
    }

    public void ResetInteraction()
    {
        hasInteracted = false;
        if (playerInRange && !isPosSelesai) InteractionManager.instance.ShowInteractPrompt();
    }
    
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player") || isPosSelesai) return;

        playerInRange = true;
        player = other.transform; 

        if (!hasInteracted && !InteractionManager.instance.isInteracting)
        {
            InteractionManager.instance.ShowInteractPrompt();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        playerInRange = false;
        player = null; 
        
        if (anim != null && !isTalking)
        {
            anim.SetBool("isTalk", false);
        }
        
        InteractionManager.instance.HideInteractPrompt();
    }
}