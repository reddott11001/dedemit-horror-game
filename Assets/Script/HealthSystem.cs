using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class HealthSystem : MonoBehaviour
{
    public static HealthSystem Instance { get; private set; }

    [Header("Health")]
    [Tooltip("Jumlah nyawa maksimal")]
    public int maxHealth = 3;

    [Header("UI Settings")]
    [Tooltip("Ukuran font heart (semakin besar semakin besar)")]
    public int heartFontSize = 36;

    [Tooltip("Ukuran kotak heart")]
    public Vector2 heartSize = new Vector2(40, 40);

    private int currentHealth;
    private bool isDead = false;

    private GameObject[] hearts = new GameObject[3];
    private GameObject gameOverUI;
    private GameObject gameOverTextObj;
    private GameObject deadTextObj;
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
        currentHealth = maxHealth;
        CreateHealthCanvas();
        CreateHearts();
        CreateGameOverUI();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.K))
            TakeDamage(1);
    }

    Font GetFont()
    {
        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (font == null)
            font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        return font;
    }

    void CreateHealthCanvas()
    {
        GameObject canvasObj = new GameObject("HealthCanvas");
        canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        
        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        scaler.referencePixelsPerUnit = 100f;
        
        canvasObj.AddComponent<GraphicRaycaster>();
    }

    public void TakeDamage(int amount)
    {
        if (isDead) return;

        currentHealth -= amount;
        currentHealth = Mathf.Max(currentHealth, 0);
        UpdateHearts();

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        isDead = true;

        GameObject staminaCanvas = GameObject.Find("StaminaCanvas");
        if (staminaCanvas != null) staminaCanvas.SetActive(false);
        GameObject inventoryCanvas = GameObject.Find("InventoryCanvas");
        if (inventoryCanvas != null) inventoryCanvas.SetActive(false);
        GameObject objectiveCanvas = GameObject.Find("ObjectiveCanvas");
        if (objectiveCanvas != null) objectiveCanvas.SetActive(false);

        if (gameOverUI != null)
        {
            gameOverUI.SetActive(true);
            if (gameOverTextObj != null)
                gameOverTextObj.SetActive(false);
            if (deadTextObj != null)
                deadTextObj.SetActive(false);
        }

        StartCoroutine(GameOverRoutine());
    }

    IEnumerator GameOverRoutine()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        PlayerMovement pm = FindObjectOfType<PlayerMovement>();
        if (pm != null) pm.enabled = false;
        MouseLook ml = FindObjectOfType<MouseLook>();
        if (ml != null) ml.enabled = false;

        yield return new WaitForSecondsRealtime(3f);

        Time.timeScale = 0f;

        if (deadTextObj != null)
            deadTextObj.SetActive(true);

        yield return new WaitForSecondsRealtime(7f);

        if (deadTextObj != null)
            deadTextObj.SetActive(false);
        if (gameOverTextObj != null)
            gameOverTextObj.SetActive(true);

        yield return new WaitForSecondsRealtime(10f);

        Time.timeScale = 1f;
        SaveSystem.ClearSave();
        SceneManager.LoadScene("Menu");
    }

    void CreateHearts()
    {
        GameObject heartsPanel = new GameObject("HeartsPanel");
        heartsPanel.transform.SetParent(canvas.transform, false);

        RectTransform panelRect = heartsPanel.AddComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(0.5f, 1);
        panelRect.anchorMax = new Vector2(0.5f, 1);
        panelRect.pivot = new Vector2(0.5f, 1);
        panelRect.sizeDelta = new Vector2(maxHealth * heartSize.x + (maxHealth - 1) * 8, heartSize.y + 20);
        panelRect.anchoredPosition = new Vector2(0, -15);

        HorizontalLayoutGroup layout = heartsPanel.AddComponent<HorizontalLayoutGroup>();
        layout.spacing = 8;
        layout.childAlignment = TextAnchor.MiddleCenter;
        layout.childForceExpandWidth = false;
        layout.childForceExpandHeight = false;

        Font font = GetFont();

        for (int i = 0; i < maxHealth; i++)
        {
            GameObject heartObj = new GameObject("Heart_" + (i + 1));
            heartObj.transform.SetParent(heartsPanel.transform, false);

            Text heartText = heartObj.AddComponent<Text>();
            heartText.text = "\u2665";
            if (font != null)
                heartText.font = font;
            heartText.fontSize = heartFontSize;
            heartText.color = Color.red;
            heartText.fontStyle = FontStyle.Bold;
            heartText.alignment = TextAnchor.MiddleCenter;

            RectTransform hr = heartObj.GetComponent<RectTransform>();
            hr.sizeDelta = heartSize;

            LayoutElement le = heartObj.AddComponent<LayoutElement>();
            le.preferredWidth = heartSize.x;
            le.preferredHeight = heartSize.y;

            hearts[i] = heartObj;
        }
    }

    void CreateGameOverUI()
    {
        gameOverUI = new GameObject("GameOverUI");
        gameOverUI.transform.SetParent(canvas.transform, false);

        RectTransform bgRect = gameOverUI.AddComponent<RectTransform>();
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.offsetMin = Vector2.zero;
        bgRect.offsetMax = Vector2.zero;

        Image bg = gameOverUI.AddComponent<Image>();
        bg.color = Color.black;

        GameObject textObj = new GameObject("GameOverText");
        textObj.transform.SetParent(gameOverUI.transform, false);

        RectTransform textRect = textObj.AddComponent<RectTransform>();
        textRect.anchorMin = new Vector2(0.5f, 0.5f);
        textRect.anchorMax = new Vector2(0.5f, 0.5f);
        textRect.pivot = new Vector2(0.5f, 0.5f);
        textRect.sizeDelta = new Vector2(800, 400);

        Font gameOverFont = GetFont();

        Text gameOverText = textObj.AddComponent<Text>();
        gameOverText.text = "kamu sudah berusaha untuk mencari jalan keluar.\n\nbertahan hidup di tempat ini yang ditinggali banyak dedemit.\n\npada akhirnya kamu tidak kuat melawan mereka.\n\nkamu telah dibawa ke alam mereka untuk selamanya...\n\n...hingga entah kapan.\n\n-BAD ENDING-";
        if (gameOverFont != null)
            gameOverText.font = gameOverFont;
        gameOverText.fontSize = 36;
        gameOverText.color = new Color(0.45f, 0f, 0f, 1f);
        gameOverText.fontStyle = FontStyle.Bold;
        gameOverText.alignment = TextAnchor.MiddleCenter;

        gameOverTextObj = textObj;

        GameObject deadObj = new GameObject("DeadText");
        deadObj.transform.SetParent(gameOverUI.transform, false);
        RectTransform deadRt = deadObj.AddComponent<RectTransform>();
        deadRt.anchorMin = new Vector2(0.5f, 0.5f);
        deadRt.anchorMax = new Vector2(0.5f, 0.5f);
        deadRt.pivot = new Vector2(0.5f, 0.5f);
        deadRt.sizeDelta = new Vector2(400, 100);
        Text deadText = deadObj.AddComponent<Text>();
        deadText.text = "DEAD";
        if (gameOverFont != null) deadText.font = gameOverFont;
        deadText.fontSize = 72;
        deadText.color = new Color(0.45f, 0f, 0f, 1f);
        deadText.fontStyle = FontStyle.Bold;
        deadText.alignment = TextAnchor.MiddleCenter;
        deadTextObj = deadObj;
        deadObj.SetActive(false);

        gameOverUI.SetActive(false);
    }

    void UpdateHearts()
    {
        for (int i = 0; i < hearts.Length; i++)
        {
            if (hearts[i] != null)
                hearts[i].SetActive(i < currentHealth);
        }
    }
}
