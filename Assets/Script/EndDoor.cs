using UnityEngine;
using UnityEngine.UI;

public class EndDoor : MonoBehaviour
{
    [Header("Key Settings")]
    [Tooltip("Nama item kunci di inventory player (harus sama persis dengan nama di ItemPickup).")]
    public string keyItemName = "Kunci";

    [Tooltip("Jumlah kunci yang dibutuhkan untuk membuka pintu akhir.")]
    public int requiredKeys = 3;

    [Header("Teleport Settings")]
    [Tooltip("Drag & drop objek 3D 'Teleport End' dari Hierarchy ke sini. Player akan di-teleport ke posisi objek ini saat semua kunci dimasukkan.")]
    public Transform teleportDestination;

    [Header("Interaction Settings")]
    public float interactDistance = 2.5f;

    // State
    private int insertedKeys = 0;
    private bool playerNearby = false;
    private Transform player;
    private CharacterController playerCC;

    // UI
    private Canvas canvas;
    private GameObject promptUI;
    private Text promptText;

    void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
            playerCC = playerObj.GetComponent<CharacterController>();
        }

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

            if (Input.GetKeyDown(KeyCode.E))
            {
                TryInsertKey();
            }
        }
    }

    void TryInsertKey()
    {
        // Sudah penuh — tidak perlu apa-apa
        if (insertedKeys >= requiredKeys) return;

        // Cek apakah player punya kunci di inventory
        if (InventorySystem.Instance == null)
        {
            Debug.LogWarning("InventorySystem tidak ditemukan!");
            return;
        }

        // Cari slot yang berisi kunci
        int keySlotIndex = -1;
        for (int i = 0; i < InventorySystem.Instance.slots.Length; i++)
        {
            if (InventorySystem.Instance.slots[i] == keyItemName &&
                InventorySystem.Instance.slotCounts[i] > 0)
            {
                keySlotIndex = i;
                break;
            }
        }

        if (keySlotIndex == -1)
        {
            // Player tidak punya kunci — ubah teks sesaat
            StartCoroutine(ShowNoKeyMessage());
            return;
        }

        // Kurangi 1 kunci dari inventory
        InventorySystem.Instance.RemoveItem(keySlotIndex);
        insertedKeys++;

        // Semua kunci sudah dimasukkan — teleport player
        if (insertedKeys >= requiredKeys)
        {
            UpdatePromptText();
            StartCoroutine(TeleportRoutine());
        }
    }

    System.Collections.IEnumerator TeleportRoutine()
    {
        // Tunjukkan pesan singkat sebelum teleport
        promptText.text = "Pintu Terbuka!";

        yield return new WaitForSeconds(1.2f);

        if (teleportDestination == null)
        {
            // Cari otomatis jika belum di-assign
            GameObject teleportObj = GameObject.Find("Teleport End");
            if (teleportObj != null)
            {
                teleportDestination = teleportObj.transform;
            }
            else
            {
                Debug.LogError("Objek 'Teleport End' tidak ditemukan di scene! Pastikan nama objek 3D Anda persis 'Teleport End'.");
                yield break;
            }
        }

        // Teleport: Matikan CC sementara agar tidak konflik dengan transform.position
        if (playerCC != null) playerCC.enabled = false;
        player.position = teleportDestination.position;
        if (playerCC != null) playerCC.enabled = true;

        // Sembunyikan prompt setelah teleport
        promptUI.SetActive(false);
    }

    System.Collections.IEnumerator ShowNoKeyMessage()
    {
        string original = promptText.text;
        promptText.text = "Tidak ada kunci!";
        promptText.color = new Color(1f, 0.3f, 0.3f, 1f); // Merah terang

        yield return new WaitForSeconds(1.5f);

        promptText.color = new Color(0.55f, 0f, 0f, 1f); // Kembali ke merah darah
        UpdatePromptText();
    }

    void UpdatePromptText()
    {
        if (promptText == null) return;

        if (insertedKeys >= requiredKeys)
        {
            promptText.text = "Pintu Terbuka!";
        }
        else
        {
            // Cek apakah player punya kunci untuk insert
            bool hasKey = false;
            if (InventorySystem.Instance != null)
            {
                for (int i = 0; i < InventorySystem.Instance.slots.Length; i++)
                {
                    if (InventorySystem.Instance.slots[i] == keyItemName &&
                        InventorySystem.Instance.slotCounts[i] > 0)
                    {
                        hasKey = true;
                        break;
                    }
                }
            }

            if (hasKey)
            {
                // Player punya kunci, tampilkan prompt tekan E
                promptText.text = $"[E] Insert Key  {insertedKeys}/{requiredKeys}";
            }
            else
            {
                // Player tidak punya kunci
                promptText.text = $"Insert {insertedKeys}/{requiredKeys} Keys";
            }
        }
    }

    void CreatePromptUI()
    {
        GameObject canvasObj = new GameObject("EndDoorPromptCanvas");
        canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        scaler.referencePixelsPerUnit = 100f;

        canvasObj.AddComponent<GraphicRaycaster>();

        promptUI = new GameObject("PromptBG");
        promptUI.transform.SetParent(canvas.transform, false);

        RectTransform bgRect = promptUI.AddComponent<RectTransform>();
        bgRect.anchorMin = new Vector2(0.5f, 0.5f);
        bgRect.anchorMax = new Vector2(0.5f, 0.5f);
        bgRect.pivot = new Vector2(0.5f, 0.5f);
        bgRect.sizeDelta = new Vector2(320, 55);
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
        promptText.text = $"Insert 0/{requiredKeys} Keys";
        promptText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        promptText.fontSize = 24;
        promptText.color = new Color(0.55f, 0f, 0f, 1f); // Merah darah
        promptText.alignment = TextAnchor.MiddleCenter;
        promptText.fontStyle = FontStyle.Bold;

        promptUI.SetActive(false);
    }
}
