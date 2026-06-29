using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class TamatTrigger : MonoBehaviour
{
    [Header("Slide Content")]
    public string[] slides = new string[] { "TAMAT", "Game by Faikhaa, Abdillah & Friends", "Terima kasih telah bermain!" };

    [Header("Text Settings")]
    public int fontSize = 42;
    public Font font;

    private Canvas canvas;
    private GameObject tamatUI;
    private Text slideText;
    private int currentIndex = 0;
    private bool isTriggered = false;

    void Start()
    {
        Collider col = GetComponent<Collider>();
        if (col == null)
        {
            col = gameObject.AddComponent<BoxCollider>();
        }
        col.isTrigger = true;

        CreateTamatUI();
    }

    void CreateTamatUI()
    {
        GameObject canvasObj = new GameObject("TamatCanvas");
        canvasObj.transform.SetParent(transform, false);
        canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 999;

        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;

        tamatUI = new GameObject("TamatPanel");
        tamatUI.transform.SetParent(canvasObj.transform, false);

        RectTransform panelRect = tamatUI.AddComponent<RectTransform>();
        panelRect.anchorMin = Vector2.zero;
        panelRect.anchorMax = Vector2.one;
        panelRect.offsetMin = Vector2.zero;
        panelRect.offsetMax = Vector2.zero;

        Image bg = tamatUI.AddComponent<Image>();
        bg.color = Color.black;

        GameObject textObj = new GameObject("SlideText");
        textObj.transform.SetParent(tamatUI.transform, false);

        RectTransform textRt = textObj.AddComponent<RectTransform>();
        textRt.anchorMin = Vector2.zero;
        textRt.anchorMax = Vector2.one;
        textRt.offsetMin = new Vector2(100, 100);
        textRt.offsetMax = new Vector2(-100, -100);

        slideText = textObj.AddComponent<Text>();
        Font f = font;
        if (f == null)
        {
            f = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (f == null)
                f = Resources.GetBuiltinResource<Font>("Arial.ttf");
        }
        slideText.font = f;
        slideText.fontSize = fontSize;
        slideText.color = Color.white;
        slideText.alignment = TextAnchor.MiddleCenter;

        GameObject hintObj = new GameObject("SkipHint");
        hintObj.transform.SetParent(tamatUI.transform, false);
        RectTransform hintRt = hintObj.AddComponent<RectTransform>();
        hintRt.anchorMin = new Vector2(0, 0);
        hintRt.anchorMax = new Vector2(1, 0);
        hintRt.pivot = new Vector2(0.5f, 0);
        hintRt.anchoredPosition = new Vector2(0, 40);
        hintRt.sizeDelta = new Vector2(0, 40);
        Text hintText = hintObj.AddComponent<Text>();
        hintText.text = "click anywhere to skip";
        hintText.font = slideText.font;
        hintText.fontSize = 20;
        hintText.fontStyle = FontStyle.Italic;
        Color hintColor = Color.white;
        hintColor.a = 0.5f;
        hintText.color = hintColor;
        hintText.alignment = TextAnchor.LowerCenter;

        tamatUI.SetActive(false);
    }

    void OnTriggerEnter(Collider other)
    {
        if (isTriggered) return;

        if (other.CompareTag("Player"))
        {
            isTriggered = true;
            TriggerEndGame(other.gameObject);
        }
    }

    void TriggerEndGame(GameObject player)
    {
        PlayerMovement pm = player.GetComponent<PlayerMovement>();
        if (pm != null) pm.enabled = false;

        MouseLook ml = player.GetComponentInChildren<MouseLook>();
        if (ml != null) ml.enabled = false;

        CharacterController cc = player.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;

        GameObject staminaCanvas = GameObject.Find("StaminaCanvas");
        if (staminaCanvas != null) staminaCanvas.SetActive(false);
        GameObject inventoryCanvas = GameObject.Find("InventoryCanvas");
        if (inventoryCanvas != null) inventoryCanvas.SetActive(false);
        GameObject objectiveCanvas = GameObject.Find("ObjectiveCanvas");
        if (objectiveCanvas != null) objectiveCanvas.SetActive(false);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        currentIndex = 0;
        ShowSlide(0);

        if (tamatUI != null)
            tamatUI.SetActive(true);
    }

    void Update()
    {
        if (!isTriggered || tamatUI == null || !tamatUI.activeInHierarchy) return;

        if (Input.GetMouseButtonDown(0))
        {
            if (currentIndex < slides.Length - 1)
            {
                currentIndex++;
                ShowSlide(currentIndex);
            }
            else
            {
                SaveSystem.ClearSave();
                SceneManager.LoadScene("Menu");
            }
        }
    }

    void ShowSlide(int index)
    {
        if (index >= 0 && index < slides.Length && slideText != null)
            slideText.text = slides[index];
    }
}
