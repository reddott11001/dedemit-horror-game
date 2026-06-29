using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    [Header("Player Target")]
    [Tooltip("Drag player object ke sini, atau biarkan auto-find")]
    public Transform player;

    [Header("Detection")]
    [Tooltip("Radius deteksi player")]
    public float detectionRadius = 20f;

    [Header("Movement (Chase)")]
    [Tooltip("Kecepatan jalan enemy saat mengejar player")]
    public float moveSpeed = 3.5f;

    [Tooltip("Kecepatan rotasi menghadap player (semakin tinggi semakin cepat)")]
    public float rotationSpeed = 5f;

    [Header("Model Offset")]
    [Tooltip("Rotasi offset Y. -90 = Kuy/Kunti (model hadap +X), 0 = Pocong (model hadap +Z)")]
    public float modelRotationOffsetY = -90f;

    [Header("Wander Settings")]
    [Tooltip("Apakah enemy berkeliaran saat tidak mengejar player?")]
    public bool canWander = true;

    [Tooltip("Kecepatan jalan santai saat berkeliaran")]
    public float wanderSpeed = 1.5f;

    [Tooltip("Waktu minimal berjalan sebelum berbelok/berhenti (detik)")]
    public float minWanderTime = 2f;

    [Tooltip("Waktu maksimal berjalan sebelum berbelok/berhenti (detik)")]
    public float maxWanderTime = 5f;

    [Tooltip("Waktu minimal berdiam diri (detik)")]
    public float minWaitTime = 1f;

    [Tooltip("Waktu maksimal berdiam diri (detik)")]
    public float maxWaitTime = 4f;

    [Header("Gravity Settings")]
    [Tooltip("Kekuatan gravitasi musuh (nilai standar bumi -9.81)")]
    public float gravity = -9.81f;

    private CharacterController controller;
    private float verticalVelocity = 0f;

    private bool isChasing = false;
    private bool isWandering = false;
    private float stateTimer = 0f;
    private Vector3 wanderDirection;

    void Start()
    {
        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
                player = playerObj.transform;
        }

        controller = GetComponent<CharacterController>();
        if (controller == null)
        {
            controller = gameObject.AddComponent<CharacterController>();
            controller.height = 2f;
            controller.radius = 0.5f;
            controller.center = Vector3.zero;
        }
    }

    void Update()
    {
        if (controller == null)
            return;

        if (controller.isGrounded && verticalVelocity < 0)
        {
            verticalVelocity = -2f;
        }
        verticalVelocity += gravity * Time.deltaTime;

        Vector3 horizontalMove = Vector3.zero;

        float distance = float.MaxValue;
        if (player != null)
        {
            distance = Vector3.Distance(transform.position, player.position);
        }

        if (player != null && distance <= detectionRadius)
        {
            isChasing = true;
            horizontalMove = GetChaseDirection(distance) * moveSpeed;
        }
        else
        {
            if (isChasing)
            {
                isChasing = false;
                stateTimer = 0f;
            }

            if (canWander)
            {
                horizontalMove = GetWanderDirection() * wanderSpeed;
            }
        }

        Vector3 finalMove = horizontalMove * Time.deltaTime + Vector3.up * verticalVelocity * Time.deltaTime;
        CollisionFlags flags = controller.Move(finalMove);

        if (!isChasing && isWandering && (flags & CollisionFlags.Sides) != 0)
        {
            stateTimer = 0f;
        }
    }

    Vector3 GetChaseDirection(float distance)
    {
        Vector3 direction = (player.position - transform.position).normalized;
        direction.y = 0;

        if (direction != Vector3.zero)
        {
            float targetAngle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg + modelRotationOffsetY;
            float smoothAngle = Mathf.LerpAngle(transform.eulerAngles.y, targetAngle, Time.deltaTime * rotationSpeed);
            transform.rotation = Quaternion.Euler(0, smoothAngle, 0);
        }

        if (distance > 1.5f)
        {
            return direction;
        }
        return Vector3.zero;
    }

    Vector3 GetWanderDirection()
    {
        stateTimer -= Time.deltaTime;

        if (stateTimer <= 0f)
        {
            isWandering = !isWandering;

            if (isWandering)
            {
                float randomAngle = Random.Range(0f, 360f);
                wanderDirection = new Vector3(Mathf.Sin(randomAngle * Mathf.Deg2Rad), 0f, Mathf.Cos(randomAngle * Mathf.Deg2Rad)).normalized;

                stateTimer = Random.Range(minWanderTime, maxWanderTime);
            }
            else
            {
                stateTimer = Random.Range(minWaitTime, maxWaitTime);
            }
        }

        if (isWandering)
        {
            if (wanderDirection != Vector3.zero)
            {
                float targetAngle = Mathf.Atan2(wanderDirection.x, wanderDirection.z) * Mathf.Rad2Deg + modelRotationOffsetY;
                float smoothAngle = Mathf.LerpAngle(transform.eulerAngles.y, targetAngle, Time.deltaTime * rotationSpeed);
                transform.rotation = Quaternion.Euler(0, smoothAngle, 0);
            }
            return wanderDirection;
        }
        return Vector3.zero;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
    }
}
