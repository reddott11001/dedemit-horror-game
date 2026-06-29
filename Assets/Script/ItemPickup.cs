using UnityEngine;
using UnityEngine.UI;

public class ItemPickup : MonoBehaviour
{
    [Header("Item Settings")]
    [Tooltip("Nama item yang akan dimasukkan ke inventory (contoh: Kris)")]
    public string itemName = "Kris";
    
    [Tooltip("Jarak interaksi untuk mengambil item")]
    public float interactDistance = 2.5f;

    private bool playerNearby = false;
    private Transform player;
    private Canvas canvas;
    private GameObject promptUI;

    void Start()
    {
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

        if (playerNearby && Input.GetKeyDown(KeyCode.E))
        {
            PickUp();
        }
    }

    void PickUp()
    {
        if (InventorySystem.Instance == null)
        {
            Debug.LogError("InventorySystem.Instance tidak ditemukan di scene!");
            return;
        }

        // Coba tambahkan item ke inventory
        bool success = InventorySystem.Instance.AddItem(itemName);

        if (success)
        {
            // Hancurkan Canvas prompt UI dan objek pickup ini
            if (canvas != null)
            {
                Destroy(canvas.gameObject);
            }
            Destroy(gameObject);
        }
        else
        {
            Debug.Log("Inventory Penuh! Tidak bisa mengambil item.");
        }
    }

    void CreatePromptUI()
    {
        GameObject canvasObj = new GameObject($"{itemName}_PromptCanvas");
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
        bgRect.sizeDelta = new Vector2(280, 50);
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

        Text text = textObj.AddComponent<Text>();
        text.text = $"Press E to pick up {itemName}";
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = 20;
        text.color = new Color(0.55f, 0f, 0f, 1f); // Merah darah
        text.alignment = TextAnchor.MiddleCenter;
        text.fontStyle = FontStyle.Bold;

        promptUI.SetActive(false);
    }
}
