using UnityEngine;
using UnityEngine.UI;

public class ObjectiveSystem : MonoBehaviour
{
    public static ObjectiveSystem Instance { get; private set; }

    [Header("Objectives")]
    public string keyObjectiveText = "Find 3 Keys";
    public string escapeObjectiveText = "Get out from here";
    public int keysRequired = 3;

    [Header("UI Settings")]
    public int fontSize = 24;
    public float spacing = 12f;
    public Vector2 offsetFromRight = new Vector2(-30, -30);

    private Text keyText;
    private Text escapeText;
    private Canvas canvas;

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
        CreateObjectiveCanvas();
        CreateObjectiveUI();
        UpdateObjectives();
    }

    void Update()
    {
        UpdateObjectives();
    }

    Font GetFont()
    {
        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (font == null)
            font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        return font;
    }

    void CreateObjectiveCanvas()
    {
        GameObject canvasObj = new GameObject("ObjectiveCanvas");
        canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        scaler.referencePixelsPerUnit = 100f;

        canvasObj.AddComponent<GraphicRaycaster>();
    }

    void CreateObjectiveUI()
    {
        Font font = GetFont();

        GameObject keyObj = new GameObject("KeyObjective");
        keyObj.transform.SetParent(canvas.transform, false);
        RectTransform keyRt = keyObj.AddComponent<RectTransform>();
        keyRt.anchorMin = new Vector2(1, 1);
        keyRt.anchorMax = new Vector2(1, 1);
        keyRt.pivot = new Vector2(1, 1);
        keyRt.sizeDelta = new Vector2(300, fontSize + 10);
        keyRt.anchoredPosition = new Vector2(offsetFromRight.x, offsetFromRight.y);

        keyText = keyObj.AddComponent<Text>();
        if (font != null)
            keyText.font = font;
        keyText.fontSize = fontSize;
        keyText.color = Color.white;
        keyText.alignment = TextAnchor.UpperRight;
        keyText.fontStyle = FontStyle.Bold;

        GameObject escapeObj = new GameObject("EscapeObjective");
        escapeObj.transform.SetParent(canvas.transform, false);
        RectTransform escapeRt = escapeObj.AddComponent<RectTransform>();
        escapeRt.anchorMin = new Vector2(1, 1);
        escapeRt.anchorMax = new Vector2(1, 1);
        escapeRt.pivot = new Vector2(1, 1);
        escapeRt.sizeDelta = new Vector2(300, fontSize + 10);
        escapeRt.anchoredPosition = new Vector2(offsetFromRight.x, offsetFromRight.y - fontSize - spacing);

        escapeText = escapeObj.AddComponent<Text>();
        if (font != null)
            escapeText.font = font;
        escapeText.fontSize = fontSize;
        escapeText.color = Color.white;
        escapeText.alignment = TextAnchor.UpperRight;
        escapeText.fontStyle = FontStyle.Bold;
    }

    public void UpdateObjectives()
    {
        int currentKeys = 0;
        if (InventorySystem.Instance != null)
        {
            for (int i = 0; i < InventorySystem.Instance.slots.Length; i++)
            {
                if (InventorySystem.Instance.slots[i] == "Key")
                    currentKeys += InventorySystem.Instance.slotCounts[i];
            }
        }

        keyText.text = keyObjectiveText + " [" + currentKeys + "/" + keysRequired + "]";
        keyText.color = (currentKeys >= keysRequired) ? Color.green : Color.white;

        escapeText.text = escapeObjectiveText;
    }
}
