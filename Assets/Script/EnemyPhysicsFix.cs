using UnityEngine;

public class EnemyPhysicsFix : MonoBehaviour
{
    [Header("Enemy Physics Settings")]
    public float enemyHeight = 1.8f;
    public float enemyRadius = 0.5f;
    public float enemyMass = 70f;
    public float groundCheckDistance = 0.1f;
    public LayerMask groundLayer;
    
    [Header("Movement")]
    public float moveSpeed = 3f;
    public float rotationSpeed = 5f;
    public bool useGravity = true;
    
    private Rigidbody rb;
    private Collider col;
    private bool isGrounded;
    private Vector3 targetPosition;

    void Start()
    {
        SetupPhysics();
    }

    void SetupPhysics()
    {
        // 1. Add/Configure Rigidbody
        rb = GetComponent<Rigidbody>();
        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody>();
            Debug.Log("[OK] Added Rigidbody to " + gameObject.name);
        }
        
        rb.mass = enemyMass;
        rb.linearDamping = 1f;
        rb.angularDamping = 0.5f;
        rb.useGravity = useGravity;
        rb.isKinematic = false;
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        Debug.Log("[OK] Configured Rigidbody");

        // 2. Add/Configure Collider
        col = GetComponent<Collider>();
        if (col == null)
        {
            CapsuleCollider capsuleCol = gameObject.AddComponent<CapsuleCollider>();
            capsuleCol.height = enemyHeight;
            capsuleCol.radius = enemyRadius;
            capsuleCol.center = new Vector3(0, enemyHeight / 2, 0);
            col = capsuleCol;
            Debug.Log("[OK] Added CapsuleCollider");
        }
        else if (col is CapsuleCollider)
        {
            CapsuleCollider capsuleCol = col as CapsuleCollider;
            capsuleCol.height = enemyHeight;
            capsuleCol.radius = enemyRadius;
            capsuleCol.center = new Vector3(0, enemyHeight / 2, 0);
            Debug.Log("[OK] Configured CapsuleCollider");
        }
        else if (col is BoxCollider)
        {
            BoxCollider boxCol = col as BoxCollider;
            boxCol.size = new Vector3(enemyRadius * 2, enemyHeight, enemyRadius * 2);
            boxCol.center = new Vector3(0, enemyHeight / 2, 0);
            Debug.Log("[OK] Configured BoxCollider");
        }

        // 3. Check if grounded
        CheckGrounded();
        
        Debug.Log("=== ENEMY PHYSICS SETUP COMPLETE ===");
    }

    void CheckGrounded()
    {
        RaycastHit hit;
        if (Physics.Raycast(transform.position, Vector3.down, out hit, groundCheckDistance + 0.1f, groundLayer))
        {
            isGrounded = true;
            Debug.Log("[OK] Enemy is grounded");
        }
        else
        {
            isGrounded = false;
            Debug.LogWarning("[WARN] Enemy is NOT grounded! Check ground layer or spawn position.");
        }
    }

    void Update()
    {
        // Keep enemy upright
        transform.rotation = Quaternion.Euler(0, transform.rotation.eulerAngles.y, 0);
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground") || collision.gameObject.layer == groundLayer)
        {
            isGrounded = true;
            Debug.Log("[OK] Enemy landed on ground");
        }
    }

    void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground") || collision.gameObject.layer == groundLayer)
        {
            isGrounded = false;
        }
    }

    [ContextMenu("Check Physics Status")]
    public void CheckPhysicsStatus()
    {
        Debug.Log("=== ENEMY PHYSICS STATUS ===");
        Debug.Log($"Object: {gameObject.name}");
        Debug.Log($"Position: {transform.position}");
        Debug.Log($"Has Rigidbody: {rb != null}");
        Debug.Log($"Has Collider: {col != null}");
        Debug.Log($"Is Grounded: {isGrounded}");
        
        if (rb != null)
        {
            Debug.Log($"  Mass: {rb.mass}");
            Debug.Log($"  Use Gravity: {rb.useGravity}");
            Debug.Log($"  Is Kinematic: {rb.isKinematic}");
        }
        
        if (col != null)
        {
            Debug.Log($"  Collider Type: {col.GetType().Name}");
            Debug.Log($"  Is Trigger: {col.isTrigger}");
        }
    }

    [ContextMenu("Teleport to Ground")]
    public void TeleportToGround()
    {
        RaycastHit hit;
        if (Physics.Raycast(transform.position + Vector3.up * 5f, Vector3.down, out hit, 100f, groundLayer))
        {
            transform.position = hit.point + Vector3.up * (enemyHeight / 2);
            Debug.Log($"[OK] Teleported to ground at {transform.position}");
        }
        else
        {
            Debug.LogError("[FAIL] No ground found below enemy!");
        }
    }
}
