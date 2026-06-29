using UnityEngine;
using UnityEngine.UI;

public class LockedDoorController : MonoBehaviour
{
    [Header("Interaction Settings")]
    public float interactDistance = 2f;
    public float rotateSpeed = 3f;

    [Header("Door Movement")]
    [Tooltip("Sudut rotasi Y saat pintu terbuka.")]
    public float openAngleY = 90f;
    [Tooltip("Offset posisi saat pintu terbuka.")]
    public Vector3 openPositionOffset = new Vector3(1.275f, 0f, 1.35f);

    [Header("Puzzle Settings")]
    [Tooltip("Label teks saat terkunci (contoh: Locked, Kunci Lt2, dll.)")]
    public string lockedLabel = "Locked";
    [Tooltip("Jumlah tuas yang harus diaktifkan untuk membuka pintu.")]
    public int requiredLevers = 3;

    private int activeLeversCount = 0;
    private bool isOpen = false;
    private bool playerNearby = false;
    private Transform player;

    private Vector3 startPosition;
    private Quaternion startRotation;
    private Vector3 targetPosition;
    private Quaternion targetRotation;

    private Canvas canvas;
    private GameObject promptUI;
    private Text promptText;

    void Start()
    {
        startPosition = transform.position;
        startRotation = transform.rotation;

        targetPosition = startPosition;
        targetRotation = startRotation;

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
            player = playerObj.transform;

        CreatePromptUI();
    }

    void Update()
    {
        if (player == null) return;

        float dist = Vector3.Distance(player.position, transform.position);
        playerNearby = dist <= interactDistance;

        promptUI.SetActive(playerNearby);

        if (playerNearby)
        {
            UpdatePromptText();

            // Hanya bisa dibuka jika tuas sudah cukup
            if (IsUnlocked() && Input.GetKeyDown(KeyCode.E))
            {
                ToggleDoor();
            }
        }

        // Pergerakan pintu menggunakan Lerp & Slerp
        transform.position = Vector3.Lerp(transform.position, targetPosition, Time.deltaTime * rotateSpeed);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * rotateSpeed);
    }

    public void ChangeLeverCount(int amount)
    {
        activeLeversCount += amount;
        activeLeversCount = Mathf.Clamp(activeLeversCount, 0, requiredLevers);
    }

    public bool IsUnlocked()
    {
        return activeLeversCount >= requiredLevers;
    }

    void ToggleDoor()
    {
        isOpen = !isOpen;

        if (isOpen)
        {
            // Buka: Rotasi Y ditambah 90 derajat
            targetRotation = startRotation * Quaternion.Euler(0, 90f, 0);
            targetPosition = startPosition + openPositionOffset;
        }
        else
        {
            // Tutup: Kembali ke rotasi awal (dikurangi 90 derajat dari posisi buka)
            targetRotation = startRotation;
            targetPosition = startPosition;
        }
    }

    void UpdatePromptText()
    {
        if (promptText == null) return;

        if (IsUnlocked())
        {
            promptText.text = "Press E";
        }
        else
        {
            promptText.text = $"{lockedLabel} ({activeLeversCount}/{requiredLevers})";
        }
    }

    void CreatePromptUI()
    {
        GameObject canvasObj = new GameObject("LockedDoorPromptCanvas");
        canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasObj.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        canvasObj.AddComponent<GraphicRaycaster>();

        promptUI = new GameObject("PromptBG");
        promptUI.transform.SetParent(canvas.transform, false);

        RectTransform bgRect = promptUI.AddComponent<RectTransform>();
        bgRect.anchorMin = new Vector2(0.5f, 0.5f);
        bgRect.anchorMax = new Vector2(0.5f, 0.5f);
        bgRect.pivot = new Vector2(0.5f, 0.5f);
        bgRect.sizeDelta = new Vector2(250, 50); // Sedikit lebih lebar untuk teks "Locked (0/3)"
        bgRect.anchoredPosition = new Vector2(0, -100);

        Image bg = promptUI.AddComponent<Image>();
        bg.color = new Color(0.2f, 0.2f, 0.2f, 0.85f);

        GameObject textObj = new GameObject("PromptText");
        textObj.transform.SetParent(promptUI.transform, false);

        RectTransform textRect = textObj.AddComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;

        promptText = textObj.AddComponent<Text>();
        promptText.text = "Locked";
        promptText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        promptText.fontSize = 26;
        promptText.color = new Color(0.55f, 0f, 0f, 1f); // Warna merah darah sesuai desain UI game
        promptText.alignment = TextAnchor.MiddleCenter;
        promptText.fontStyle = FontStyle.Bold;

        promptUI.SetActive(false);
    }
}
