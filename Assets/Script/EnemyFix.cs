using UnityEngine;

public class EnemyFix : MonoBehaviour
{
    [Header("Enemy Settings")]
    public float height = 1.8f;
    public float radius = 0.5f;
    
    void Start()
    {
        FixEnemy();
    }

    void FixEnemy()
    {
        // 1. Hapus Rigidbody yang bikin jatuh
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            Destroy(rb);
            Debug.Log("[OK] Removed Rigidbody dari " + gameObject.name);
        }

        // 2. Tambah/fix Collider
        Collider col = GetComponent<Collider>();
        if (col == null)
        {
            CapsuleCollider capsule = gameObject.AddComponent<CapsuleCollider>();
            capsule.height = height;
            capsule.radius = radius;
            capsule.center = new Vector3(0, height / 2, 0);
            capsule.isTrigger = false;
            Debug.Log("[OK] Added CapsuleCollider");
        }
        else
        {
            col.isTrigger = false;
            Debug.Log("[OK] Fixed Collider (isTrigger = false)");
        }

        // 3. Pastikan ada CharacterController (optional, untuk movement nanti)
        if (GetComponent<CharacterController>() == null)
        {
            CharacterController cc = gameObject.AddComponent<CharacterController>();
            cc.height = height;
            cc.radius = radius;
            cc.center = new Vector3(0, height / 2, 0);
            Debug.Log("[OK] Added CharacterController");
        }

        Debug.Log("=== ENEMY FIX COMPLETE ===");
    }

    [ContextMenu("Check Enemy Setup")]
    public void CheckSetup()
    {
        Debug.Log("=== ENEMY CHECK ===");
        Debug.Log($"Name: {gameObject.name}");
        Debug.Log($"Has Rigidbody: {GetComponent<Rigidbody>() != null}");
        Debug.Log($"Has Collider: {GetComponent<Collider>() != null}");
        Debug.Log($"Has CharacterController: {GetComponent<CharacterController>() != null}");
        
        Collider col = GetComponent<Collider>();
        if (col != null)
        {
            Debug.Log($"  Is Trigger: {col.isTrigger}");
        }
    }
}
