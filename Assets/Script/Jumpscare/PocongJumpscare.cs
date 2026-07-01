using UnityEngine;
using UnityEngine.UI;

public class SimpleJumpscare : MonoBehaviour
{
    [Header("Jumpscare UI")]
    [SerializeField, Tooltip("Drag GameObject UI dari Hierarchy (bukan dari Project)")]
    private GameObject jumpscareUI;
    
    [Header("Jumpscare Sound")]
    [SerializeField, Tooltip("Drag file audio (.wav/.mp3) dari Project")]
    private AudioClip jumpscareClip;
    
    [SerializeField, Tooltip("Volume suara (0-1)"), Range(0f, 1f)]
    private float volume = 1f;
    
    [Header("Settings")]
    [SerializeField, Tooltip("Berapa lama jumpscare UI ditampilkan (detik)")]
    private float displayDuration = 1.0f;
    
    [SerializeField, Tooltip("Hapus enemy ini setelah jumpscare?")]
    private bool destroyEnemyAfterJumpscare = true;

    [Header("Trigger")]
    [SerializeField, Tooltip("Radius trigger jumpscare (kelipatan dari ukuran collider enemy)")]
    private float triggerRadiusMultiplier = 2.5f;

    [Header("Teleport")]
    [SerializeField, Tooltip("Teleport player ke objek ini setelah jumpscare selesai")]
    private Transform teleportDestination;

    [SerializeField, Tooltip("Nama objek tujuan teleport jika field di atas kosong")]
    private string teleportTargetName = "Spawn";

    private bool hasTriggered = false;
    private AudioSource audioSource;
    private GameObject player;

    [Header("Line of Sight")]
    [SerializeField, Tooltip("Cek apakah ada penghalang antara enemy dan player sebelum trigger?")]
    private bool requireLineOfSight = true;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();
        
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0;

        BoxCollider box = GetComponent<BoxCollider>();
        if (box != null)
        {
            SphereCollider trigger = gameObject.AddComponent<SphereCollider>();
            trigger.isTrigger = true;
            trigger.radius = Mathf.Max(box.size.x, box.size.z) * triggerRadiusMultiplier;
            trigger.center = box.center;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !hasTriggered)
        {
            if (requireLineOfSight && !HasLineOfSight(other.transform))
                return;

            hasTriggered = true;
            player = other.gameObject;

            if (jumpscareUI != null)
                jumpscareUI.SetActive(true);
            else
                Debug.LogWarning("Jumpscare UI tidak di-set! Drag GameObject UI dari Hierarchy ke field 'Jumpscare UI'");

            if (jumpscareClip != null && audioSource != null)
            {
                audioSource.PlayOneShot(jumpscareClip, volume);
            }
            else
            {
                Debug.LogWarning("Jumpscare Sound tidak di-set! Drag file audio ke field 'Jumpscare Clip'");
            }

            if (HealthSystem.Instance != null)
                HealthSystem.Instance.TakeDamage(1);

            Invoke("HideJumpscare", displayDuration);
        }
    }

    void HideJumpscare()
    {
        if (jumpscareUI != null)
            jumpscareUI.SetActive(false);

        TeleportPlayerToSpawn();

        if (destroyEnemyAfterJumpscare)
        {
            Destroy(this.gameObject);
        }
    }

    void TeleportPlayerToSpawn()
    {
        if (player == null) return;

        Transform dest = teleportDestination;
        if (dest == null)
        {
            GameObject spawnObj = GameObject.Find(teleportTargetName);
            if (spawnObj == null)
                spawnObj = GameObject.Find(teleportTargetName.ToLower());
            if (spawnObj == null)
                spawnObj = GameObject.Find(teleportTargetName.ToUpper());
            if (spawnObj != null)
                dest = spawnObj.transform;
        }

        if (dest == null)
        {
            Debug.LogWarning("SimpleJumpscare: Objek '" + teleportTargetName + "' tidak ditemukan!");
            return;
        }

        CharacterController cc = player.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;
        player.transform.position = dest.position;
        player.transform.rotation = dest.rotation;
        if (cc != null) cc.enabled = true;

        Debug.Log("SimpleJumpscare: Player diteleport ke " + dest.name);
    }

    private bool HasLineOfSight(Transform target)
    {
        Vector3 origin = transform.position + Vector3.up * 1.5f;
        Vector3 destination = target.position + Vector3.up * 1f;
        Vector3 direction = (destination - origin).normalized;
        float distance = Vector3.Distance(origin, destination);
        
        RaycastHit[] hits = Physics.RaycastAll(origin, direction, distance, ~0, QueryTriggerInteraction.Ignore);
        
        foreach (RaycastHit hit in hits)
        {
            if (!hit.collider.CompareTag("Player") && hit.collider.gameObject != gameObject)
            {
                return false;
            }
        }
        
        return true;
    }

    #region Editor Helper
    #if UNITY_EDITOR
    [UnityEditor.MenuItem("GameObject/Jumpscare/Create Jumpscare UI")]
    public static void CreateJumpscareUI()
    {
        Canvas canvas = Object.FindObjectOfType<Canvas>();
        if (canvas == null)
        {
            GameObject canvasObj = new GameObject("Canvas");
            canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObj.AddComponent<CanvasScaler>();
            canvasObj.AddComponent<GraphicRaycaster>();
        }

        GameObject jumpscareObj = new GameObject("JumpscareUI");
        jumpscareObj.transform.SetParent(canvas.transform, false);

        RectTransform rect = jumpscareObj.AddComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        Image img = jumpscareObj.AddComponent<Image>();
        img.color = Color.black;
        img.preserveAspect = true;

        jumpscareObj.SetActive(false);

        Debug.Log("Jumpscare UI created! Drag object 'JumpscareUI' dari Hierarchy ke field 'Jumpscare UI' di SimpleJumpscare");
        UnityEditor.Selection.activeGameObject = jumpscareObj;
    }
    #endif
    #endregion
}
