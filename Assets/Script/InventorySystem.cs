using UnityEngine;
using UnityEngine.UI;

public class InventorySystem : MonoBehaviour
{
    public static InventorySystem Instance { get; private set; }

    [System.Serializable]
    public struct HandItemMapping
    {
        [Tooltip("Nama item di inventory (contoh: Kris, Senter, Kunci)")]
        public string itemName;
        [Tooltip("GameObject visual benda di tangan kanan player (jadikan child dari Main Camera)")]
        public GameObject handVisual;
    }

    [Header("Weapon & Item References in Hand")]
    [Tooltip("Daftar benda yang bisa dipegang di tangan kanan player sesuai nama item di inventory.")]
    public HandItemMapping[] handItems;

    [Header("Inventory Data")]
    public string[] slots = new string[4];
    public int[] slotCounts = new int[4]; // Menyimpan jumlah stack untuk masing-masing slot
    public int selectedSlotIndex = 0;

    [Header("UI Styling")]
    public Vector2 slotSize = new Vector2(80, 80);
    public float slotSpacing = 15f;

    private Canvas canvas;
    private GameObject inventoryPanel;
    private GameObject[] slotUIs = new GameObject[4];
    private Image[] slotBackgrounds = new Image[4];
    private Text[] slotTexts = new Text[4];
    private Text[] slotCountTexts = new Text[4]; // UI teks angka stack item

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }
        Instance = this;
    }

    void Start()
    {
        // Pengaman: Inisialisasi slotCounts jika belum dibuat
        if (slotCounts == null || slotCounts.Length != 4)
        {
            slotCounts = new int[4];
        }

        // Pastikan semua visual benda di tangan nonaktif di awal game
        if (handItems != null)
        {
            foreach (var item in handItems)
            {
                if (item.handVisual != null)
                {
                    item.handVisual.SetActive(false);
                }
            }
        }

        CreateInventoryUI();
        UpdateInventoryUI();
        UpdateWeaponInHand();
    }

    void Update()
    {
        HandleSlotSelection();
    }

    void HandleSlotSelection()
    {
        int prevIndex = selectedSlotIndex;

        // Pilihan slot menggunakan angka 1, 2, 3, 4
        if (Input.GetKeyDown(KeyCode.Alpha1)) selectedSlotIndex = 0;
        else if (Input.GetKeyDown(KeyCode.Alpha2)) selectedSlotIndex = 1;
        else if (Input.GetKeyDown(KeyCode.Alpha3)) selectedSlotIndex = 2;
        else if (Input.GetKeyDown(KeyCode.Alpha4)) selectedSlotIndex = 3;

        // Pilihan slot menggunakan scroll wheel mouse
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (scroll > 0f)
        {
            selectedSlotIndex = (selectedSlotIndex - 1 + 4) % 4;
        }
        else if (scroll < 0f)
        {
            selectedSlotIndex = (selectedSlotIndex + 1) % 4;
        }

        if (prevIndex != selectedSlotIndex)
        {
            UpdateInventoryUI();
            UpdateWeaponInHand();
        }
    }

    public bool AddItem(string itemName)
    {
        // 1. Cek apakah item yang sama sudah ada di salah satu slot untuk di-stack
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i] == itemName)
            {
                slotCounts[i]++;
                UpdateInventoryUI();
                UpdateWeaponInHand();
                return true;
            }
        }

        // 2. Jika belum ada, cari slot kosong pertama untuk menaruh item baru
        for (int i = 0; i < slots.Length; i++)
        {
            if (string.IsNullOrEmpty(slots[i]))
            {
                slots[i] = itemName;
                slotCounts[i] = 1;
                UpdateInventoryUI();
                UpdateWeaponInHand();
                return true;
            }
        }
        return false; // Inventory penuh
    }

    public void RemoveItem(int index)
    {
        if (index >= 0 && index < slots.Length)
        {
            if (slotCounts[index] > 0)
            {
                slotCounts[index]--;
                // Jika stack habis, kosongkan slot nama item-nya
                if (slotCounts[index] <= 0)
                {
                    slots[index] = "";
                }
                UpdateInventoryUI();
                UpdateWeaponInHand();
            }
        }
    }

    public void UpdateWeaponInHand()
    {
        string currentItem = slots[selectedSlotIndex];

        if (handItems == null) return;

        // Loop untuk mengaktifkan/menonaktifkan visual benda di tangan secara dinamis
        foreach (var item in handItems)
        {
            if (item.handVisual != null)
            {
                // Aktif jika nama item di inventory tidak kosong dan cocok dengan nama pemetaan
                bool shouldActivate = !string.IsNullOrEmpty(currentItem) && item.itemName == currentItem;
                item.handVisual.SetActive(shouldActivate);
            }
        }
    }

    public void UpdateInventoryUI()
    {
        for (int i = 0; i < 4; i++)
        {
            // Tampilkan nama item di slot UI
            if (slotTexts[i] != null)
            {
                slotTexts[i].text = string.IsNullOrEmpty(slots[i]) ? "" : slots[i];
            }

            // Tampilkan jumlah stack di pojok kanan bawah (hanya muncul jika > 1)
            if (slotCountTexts[i] != null)
            {
                if (!string.IsNullOrEmpty(slots[i]) && slotCounts[i] > 1)
                {
                    slotCountTexts[i].text = slotCounts[i].ToString();
                }
                else
                {
                    slotCountTexts[i].text = "";
                }
            }

            // Beri warna highlight merah jika slot sedang dipilih
            if (slotBackgrounds[i] != null)
            {
                if (i == selectedSlotIndex)
                {
                    slotBackgrounds[i].color = new Color(0.55f, 0f, 0f, 0.9f); // Merah darah khas game
                }
                else
                {
                    slotBackgrounds[i].color = new Color(0.15f, 0.15f, 0.15f, 0.75f); // Abu-abu gelap
                }
            }
        }
    }

    void CreateInventoryUI()
    {
        GameObject canvasObj = new GameObject("InventoryCanvas");
        canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        
        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        scaler.referencePixelsPerUnit = 100f;
        
        canvasObj.AddComponent<GraphicRaycaster>();

        inventoryPanel = new GameObject("InventoryPanel");
        inventoryPanel.transform.SetParent(canvas.transform, false);

        RectTransform panelRt = inventoryPanel.AddComponent<RectTransform>();
        panelRt.anchorMin = new Vector2(0.5f, 0f);
        panelRt.anchorMax = new Vector2(0.5f, 0f);
        panelRt.pivot = new Vector2(0.5f, 0f);
        
        float panelWidth = (slotSize.x * 4) + (slotSpacing * 3) + 20f;
        panelRt.sizeDelta = new Vector2(panelWidth, slotSize.y + 20f);
        panelRt.anchoredPosition = new Vector2(0, 20f);

        Image panelBg = inventoryPanel.AddComponent<Image>();
        panelBg.color = new Color(0.05f, 0.05f, 0.05f, 0.6f);

        float startX = -((panelWidth - 20f) / 2f) + (slotSize.x / 2f);

        for (int i = 0; i < 4; i++)
        {
            GameObject slotObj = new GameObject($"Slot_{i + 1}");
            slotObj.transform.SetParent(inventoryPanel.transform, false);

            RectTransform slotRt = slotObj.AddComponent<RectTransform>();
            slotRt.anchorMin = new Vector2(0.5f, 0.5f);
            slotRt.anchorMax = new Vector2(0.5f, 0.5f);
            slotRt.pivot = new Vector2(0.5f, 0.5f);
            slotRt.sizeDelta = slotSize;
            slotRt.anchoredPosition = new Vector2(startX + (i * (slotSize.x + slotSpacing)), 0f);

            slotBackgrounds[i] = slotObj.AddComponent<Image>();

            // Nomor slot kecil di pojok kiri atas
            GameObject numObj = new GameObject("Number");
            numObj.transform.SetParent(slotObj.transform, false);
            RectTransform numRt = numObj.AddComponent<RectTransform>();
            numRt.anchorMin = new Vector2(0, 1);
            numRt.anchorMax = new Vector2(0, 1);
            numRt.pivot = new Vector2(0, 1);
            numRt.sizeDelta = new Vector2(20, 20);
            numRt.anchoredPosition = new Vector2(6f, -6f);

            Text numText = numObj.AddComponent<Text>();
            numText.text = (i + 1).ToString();
            numText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            numText.fontSize = 16;
            numText.color = new Color(0.8f, 0.8f, 0.8f, 1f);
            numText.alignment = TextAnchor.UpperLeft;
            numText.fontStyle = FontStyle.Bold;

            // Nama Item di tengah slot
            GameObject textObj = new GameObject("ItemText");
            textObj.transform.SetParent(slotObj.transform, false);
            RectTransform textRt = textObj.AddComponent<RectTransform>();
            textRt.anchorMin = Vector2.zero;
            textRt.anchorMax = Vector2.one;
            textRt.offsetMin = new Vector2(5, 5);
            textRt.offsetMax = new Vector2(-5, -5);

            slotTexts[i] = textObj.AddComponent<Text>();
            slotTexts[i].font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            slotTexts[i].fontSize = 18;
            slotTexts[i].color = Color.white;
            slotTexts[i].alignment = TextAnchor.MiddleCenter;
            slotTexts[i].fontStyle = FontStyle.Bold;

            // Teks Jumlah Stack di pojok kanan bawah
            GameObject countObj = new GameObject("CountText");
            countObj.transform.SetParent(slotObj.transform, false);
            RectTransform countRt = countObj.AddComponent<RectTransform>();
            countRt.anchorMin = new Vector2(1, 0); // Kanan Bawah
            countRt.anchorMax = new Vector2(1, 0);
            countRt.pivot = new Vector2(1, 0);
            countRt.sizeDelta = new Vector2(35, 25);
            countRt.anchoredPosition = new Vector2(-6f, 6f); // Masuk sedikit dari border

            slotCountTexts[i] = countObj.AddComponent<Text>();
            slotCountTexts[i].font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            slotCountTexts[i].fontSize = 16;
            slotCountTexts[i].color = new Color(0.9f, 0.75f, 0.15f, 1f); // Warna kuning emas menyala
            slotCountTexts[i].alignment = TextAnchor.LowerRight;
            slotCountTexts[i].fontStyle = FontStyle.Bold;

            slotUIs[i] = slotObj;
        }
    }
}
