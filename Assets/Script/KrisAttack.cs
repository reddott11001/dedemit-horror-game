using UnityEngine;

public class KrisAttack : MonoBehaviour
{
    [Header("Attack Settings")]
    [Tooltip("Nama item kris di inventory (harus sama persis)")]
    public string krisItemName = "Kris";

    [Tooltip("Damage per serangan")]
    public int attackDamage = 1;

    [Tooltip("Jangkauan serangan (meter)")]
    public float attackRange = 2.5f;

    [Tooltip("Cooldown antar serangan (detik)")]
    public float attackCooldown = 0.6f;

    [Header("Swing Animation")]
    [Tooltip("Transform kris di tangan player (child dari camera)")]
    public Transform krisTransform;

    [Tooltip("Rotasi swing (derajat). Atur X/Y/Z di Inspector sampai dapat arah tebasan yang pas.")]
    public Vector3 swingEuler = new Vector3(-55f, 0f, 0f);

    [Tooltip("Kecepatan animasi swing")]
    public float swingSpeed = 12f;

    [Header("Camera Reference")]
    public Camera playerCamera;

    // State
    private float lastAttackTime = -99f;
    private bool isSwinging = false;
    private float swingTimer = 0f;
    private float swingDuration = 0f;
    private Quaternion defaultLocalRotation;
    private Quaternion swingRotation;
    private bool hasDamageDealt = false;

    void Start()
    {
        if (playerCamera == null)
            playerCamera = Camera.main;

        // Simpan rotasi default kris
        if (krisTransform != null)
            defaultLocalRotation = krisTransform.localRotation;
    }

    void Update()
    {
        // Hanya bisa menyerang jika slot aktif di inventory adalah Kris
        if (!IsKrisEquipped()) return;

        // Input klik kiri
        if (Input.GetMouseButtonDown(0) && Time.time - lastAttackTime >= attackCooldown)
        {
            StartSwing();
        }

        // Animasi swing
        if (isSwinging)
        {
            AnimateSwing();
        }
    }

    bool IsKrisEquipped()
    {
        if (InventorySystem.Instance == null) return false;
        int idx = InventorySystem.Instance.selectedSlotIndex;
        string[] slots = InventorySystem.Instance.slots;
        if (idx < 0 || idx >= slots.Length) return false;
        return slots[idx] == krisItemName;
    }

    void StartSwing()
    {
        lastAttackTime = Time.time;
        isSwinging = true;
        hasDamageDealt = false;
        swingTimer = 0f;
        swingDuration = 1f / swingSpeed;

        if (krisTransform != null)
        {
            swingRotation = defaultLocalRotation * Quaternion.Euler(swingEuler);
        }
    }

    void AnimateSwing()
    {
        if (krisTransform == null)
        {
            isSwinging = false;
            return;
        }

        swingTimer += Time.deltaTime;
        float progress = swingTimer / attackCooldown;

        if (progress < 0.5f)
        {
            // Fase 1: Ayun ke bawah (0 -> 0.5)
            float t = progress / 0.5f;
            krisTransform.localRotation = Quaternion.Slerp(defaultLocalRotation, swingRotation, t);

            // Deteksi hit di tengah swing (saat t ~= 0.5 agar terasa responsive)
            if (!hasDamageDealt && t >= 0.4f)
            {
                hasDamageDealt = true;
                PerformHitDetection();
            }
        }
        else if (progress < 1f)
        {
            // Fase 2: Kembalikan kris ke posisi semula (0.5 -> 1.0)
            float t = (progress - 0.5f) / 0.5f;
            krisTransform.localRotation = Quaternion.Slerp(swingRotation, defaultLocalRotation, t);
        }
        else
        {
            // Selesai — reset ke rotasi awal
            krisTransform.localRotation = defaultLocalRotation;
            isSwinging = false;
        }
    }

    void PerformHitDetection()
    {
        if (playerCamera == null) return;

        // Raycast dari tengah kamera ke depan sejauh attackRange
        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, attackRange))
        {
            // Coba cari EnemyHealth di objek yang kena / parent-nya
            EnemyHealth enemyHealth = hit.collider.GetComponentInParent<EnemyHealth>();
            if (enemyHealth == null)
                enemyHealth = hit.collider.GetComponent<EnemyHealth>();

            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(attackDamage);
                Debug.Log("Hit: " + hit.collider.name + " | Damage: " + attackDamage);
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        if (playerCamera == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawRay(playerCamera.transform.position, playerCamera.transform.forward * attackRange);
    }
}
