using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class InGamePauseMenu : MonoBehaviour
{
    private static InGamePauseMenu instance;

    [Header("Background Settings")]
    public Color backgroundColor = new Color(0.15f, 0.15f, 0.15f, 0.75f);

    [Header("Audio Settings")]
    [Tooltip("Sound played when Resume is clicked")]
    public AudioClip resumeClickSound;
    [Tooltip("Sound played when Save&Quit is clicked")]
    public AudioClip saveQuitClickSound;

    [Header("Title Settings")]
    public string titleTextString = "Pause Menu";
    public int titleFontSize = 54;
    public Vector2 titleAnchoredPosition = new Vector2(0, 200);

    [Header("Resume Button Settings")]
    [Tooltip("Leave empty to use text only")]
    public Sprite resumeButtonImage;
    public Vector2 resumeButtonPosition = new Vector2(0, 70);
    public Vector2 resumeButtonSize = new Vector2(300, 60);
    public string resumeTextString = "Resume";
    public int resumeFontSize = 44;

    [Header("Save & Quit Button Settings")]
    [Tooltip("Leave empty to use text only")]
    public Sprite saveQuitButtonImage;
    public Vector2 saveQuitButtonPosition = new Vector2(0, -10);
    public Vector2 saveQuitButtonSize = new Vector2(300, 60);
    public string saveQuitTextString = "Save&Quit";
    public int saveQuitFontSize = 44;

    [Header("Sensitivity Slider Settings")]
    public Vector2 sliderRowPosition = new Vector2(0, -120);
    public Vector2 sliderRowSize = new Vector2(600, 100);
    public Vector2 sliderLabelPosition = new Vector2(10, 0);
    public Vector2 sliderLabelSize = new Vector2(220, 100);
    public int sliderLabelFontSize = 32;
    public Vector2 sliderPosition = new Vector2(250, 0);
    public Vector2 sliderSize = new Vector2(300, 20);
    public float minSensitivity = 25f;
    public float maxSensitivity = 400f;

    private GameObject pauseMenuCanvas;
    private AudioSource audioSource;
    private bool isPaused = false;
    private float savedSensitivity = 100f;

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(this);
            return;
        }
        instance = this;
    }

    void Start()
    {
        // Add AudioSource if missing
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;

        // Load mouse sensitivity from PlayerPrefs
        savedSensitivity = PlayerPrefs.GetFloat("MouseSensitivity", 100f);
        ApplySensitivity(savedSensitivity);

        // Build UI from scratch
        CreatePauseMenuUI();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
            {
                ResumeGame();
            }
            else
            {
                PauseGame();
            }
        }
    }

    private void CreatePauseMenuUI()
    {
        // 1. Create Canvas
        pauseMenuCanvas = new GameObject("PauseMenuCanvas");
        Canvas canvas = pauseMenuCanvas.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        
        CanvasScaler scaler = pauseMenuCanvas.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        scaler.referencePixelsPerUnit = 100f;
        
        pauseMenuCanvas.AddComponent<GraphicRaycaster>();
        DontDestroyOnLoad(pauseMenuCanvas);

        // 2. Create Background Panel
        GameObject backgroundPanel = new GameObject("BackgroundPanel");
        backgroundPanel.transform.SetParent(pauseMenuCanvas.transform, false);
        RectTransform bgRt = backgroundPanel.AddComponent<RectTransform>();
        bgRt.anchorMin = Vector2.zero;
        bgRt.anchorMax = Vector2.one;
        bgRt.offsetMin = Vector2.zero;
        bgRt.offsetMax = Vector2.zero;
        Image bgImg = backgroundPanel.AddComponent<Image>();
        bgImg.color = backgroundColor;

        // 3. Create Title: "Pause Menu"
        GameObject titleObj = new GameObject("TitleText");
        titleObj.transform.SetParent(backgroundPanel.transform, false);
        RectTransform titleRt = titleObj.AddComponent<RectTransform>();
        titleRt.anchorMin = new Vector2(0.5f, 0.5f);
        titleRt.anchorMax = new Vector2(0.5f, 0.5f);
        titleRt.pivot = new Vector2(0.5f, 0.5f);
        titleRt.sizeDelta = new Vector2(500, 100);
        titleRt.anchoredPosition = titleAnchoredPosition;

        Text titleText = titleObj.AddComponent<Text>();
        titleText.text = titleTextString;
        titleText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        titleText.fontSize = titleFontSize;
        titleText.fontStyle = FontStyle.Bold;
        titleText.color = Color.white;
        titleText.alignment = TextAnchor.MiddleCenter;

        // 4. Create Resume Button
        CreateButton(backgroundPanel.transform, "ResumeButton", resumeButtonImage, resumeButtonPosition, resumeButtonSize, resumeTextString, resumeFontSize, ResumeGame);

        // 5. Create Save&Quit Button
        CreateButton(backgroundPanel.transform, "SaveQuitButton", saveQuitButtonImage, saveQuitButtonPosition, saveQuitButtonSize, saveQuitTextString, saveQuitFontSize, SaveAndQuitGame);

        // 6. Create Sensitivity Slider Row
        GameObject sensitivityRow = new GameObject("SensitivityRow");
        sensitivityRow.transform.SetParent(backgroundPanel.transform, false);
        RectTransform rowRt = sensitivityRow.AddComponent<RectTransform>();
        rowRt.anchorMin = new Vector2(0.5f, 0.5f);
        rowRt.anchorMax = new Vector2(0.5f, 0.5f);
        rowRt.pivot = new Vector2(0.5f, 0.5f);
        rowRt.sizeDelta = sliderRowSize;
        rowRt.anchoredPosition = sliderRowPosition;

        // 6.1 Label
        GameObject labelObj = new GameObject("Label");
        labelObj.transform.SetParent(sensitivityRow.transform, false);
        RectTransform labelRt = labelObj.AddComponent<RectTransform>();
        labelRt.anchorMin = new Vector2(0, 0.5f);
        labelRt.anchorMax = new Vector2(0, 0.5f);
        labelRt.pivot = new Vector2(0, 0.5f);
        labelRt.sizeDelta = sliderLabelSize;
        labelRt.anchoredPosition = sliderLabelPosition;

        Text labelText = labelObj.AddComponent<Text>();
        labelText.text = "Mouse\nsensitivity:";
        labelText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        labelText.fontSize = sliderLabelFontSize;
        labelText.fontStyle = FontStyle.Bold;
        labelText.color = Color.white;
        labelText.alignment = TextAnchor.MiddleRight;
        labelText.lineSpacing = 0.9f;

        // 6.2 Slider Component
        GameObject sliderObj = new GameObject("Slider");
        sliderObj.transform.SetParent(sensitivityRow.transform, false);

        Slider slider = sliderObj.AddComponent<Slider>();
        slider.minValue = minSensitivity;
        slider.maxValue = maxSensitivity;
        slider.value = savedSensitivity;

        RectTransform sliderRt = slider.GetComponent<RectTransform>();
        sliderRt.anchorMin = new Vector2(0, 0.5f);
        sliderRt.anchorMax = new Vector2(0, 0.5f);
        sliderRt.pivot = new Vector2(0, 0.5f);
        sliderRt.sizeDelta = sliderSize;
        sliderRt.anchoredPosition = sliderPosition;

        // Slider Background Track (A thin line) - RED
        GameObject trackObj = new GameObject("BackgroundTrack");
        trackObj.transform.SetParent(sliderObj.transform, false);
        RectTransform trackRt = trackObj.AddComponent<RectTransform>();
        trackRt.anchorMin = new Vector2(0, 0.4f);
        trackRt.anchorMax = new Vector2(1, 0.6f);
        trackRt.offsetMin = Vector2.zero;
        trackRt.offsetMax = Vector2.zero;
        Image trackImg = trackObj.AddComponent<Image>();
        trackImg.color = new Color(0.5f, 0.5f, 0.5f, 1f); // GRAY
        slider.targetGraphic = trackImg;

        // Slider Fill - GREEN (Nested to prevent Unity Slider override)
        GameObject fillArea = new GameObject("FillArea");
        fillArea.transform.SetParent(sliderObj.transform, false);
        RectTransform fillAreaRt = fillArea.AddComponent<RectTransform>();
        fillAreaRt.anchorMin = Vector2.zero;
        fillAreaRt.anchorMax = Vector2.one;
        fillAreaRt.offsetMin = Vector2.zero;
        fillAreaRt.offsetMax = Vector2.zero;

        GameObject fillObj = new GameObject("Fill");
        fillObj.transform.SetParent(fillArea.transform, false);
        RectTransform fillRt = fillObj.AddComponent<RectTransform>();
        fillRt.anchorMin = Vector2.zero;
        fillRt.anchorMax = Vector2.one;
        Image fillImg = fillObj.AddComponent<Image>();
        fillImg.color = new Color(0, 0, 0, 0); // Transparent container
        slider.fillRect = fillRt;

        // Actual thin green line inside the fill container (3x thinner than track)
        GameObject fillVisualObj = new GameObject("FillVisual");
        fillVisualObj.transform.SetParent(fillObj.transform, false);
        RectTransform fillVisualRt = fillVisualObj.AddComponent<RectTransform>();
        fillVisualRt.anchorMin = new Vector2(0, 0.467f);
        fillVisualRt.anchorMax = new Vector2(1, 0.533f);
        fillVisualRt.offsetMin = Vector2.zero;
        fillVisualRt.offsetMax = Vector2.zero;
        Image fillVisualImg = fillVisualObj.AddComponent<Image>();
        fillVisualImg.color = new Color(0.75f, 0.75f, 0.75f, 1f); // LIGHT GRAY

        // Slider Handle Area
        GameObject handleArea = new GameObject("HandleArea");
        handleArea.transform.SetParent(sliderObj.transform, false);
        RectTransform handleAreaRt = handleArea.AddComponent<RectTransform>();
        handleAreaRt.anchorMin = Vector2.zero;
        handleAreaRt.anchorMax = Vector2.one;
        handleAreaRt.offsetMin = new Vector2(5, 0);
        handleAreaRt.offsetMax = new Vector2(-5, 0);

        // Slider Handle (Draggable knob) - BLUE
        GameObject handleObj = new GameObject("Handle");
        handleObj.transform.SetParent(handleArea.transform, false);
        RectTransform handleRt = handleObj.AddComponent<RectTransform>();
        handleRt.anchorMin = new Vector2(0, 0.5f);
        handleRt.anchorMax = new Vector2(0, 0.5f);
        handleRt.pivot = new Vector2(0.5f, 0.5f);
        handleRt.sizeDelta = new Vector2(16, 28);
        Image handleImg = handleObj.AddComponent<Image>();
        handleImg.color = new Color(0.9f, 0.9f, 0.9f, 1f); // LIGHT GRAY
        slider.handleRect = handleRt;

        slider.onValueChanged.AddListener(OnSensitivitySliderChanged);

        // Hide at start
        pauseMenuCanvas.SetActive(false);
    }

    private void CreateButton(Transform parent, string name, Sprite btnSprite, Vector2 position, Vector2 size, string textLabel, int fontSize, UnityEngine.Events.UnityAction onClick)
    {
        GameObject btnObj = new GameObject(name);
        btnObj.transform.SetParent(parent, false);

        RectTransform rt = btnObj.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = size;
        rt.anchoredPosition = position;

        Image img = btnObj.AddComponent<Image>();
        if (btnSprite != null)
        {
            img.sprite = btnSprite;
            img.color = Color.white;
        }
        else
        {
            img.color = new Color(0, 0, 0, 0); // Transparent if no image provided
        }

        Button btn = btnObj.AddComponent<Button>();
        btn.targetGraphic = img;
        btn.onClick.AddListener(onClick);

        // Text display on top of button
        GameObject textObj = new GameObject("Text");
        textObj.transform.SetParent(btnObj.transform, false);
        RectTransform textRt = textObj.AddComponent<RectTransform>();
        textRt.anchorMin = Vector2.zero;
        textRt.anchorMax = Vector2.one;
        textRt.offsetMin = Vector2.zero;
        textRt.offsetMax = Vector2.zero;

        Text txt = textObj.AddComponent<Text>();
        txt.text = textLabel;
        txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        txt.fontSize = fontSize;
        txt.fontStyle = FontStyle.Bold;
        txt.color = Color.white;
        txt.alignment = TextAnchor.MiddleCenter;

        // If custom image is used, we can hide the text or let it be on top.
        // Usually, if they supply an image, they want the text hidden or layered.
    }

    private void OnSensitivitySliderChanged(float value)
    {
        savedSensitivity = value;
        PlayerPrefs.SetFloat("MouseSensitivity", value);
        ApplySensitivity(value);
    }

    private void ApplySensitivity(float value)
    {
        MouseLook ml = FindObjectOfType<MouseLook>();
        if (ml != null)
        {
            ml.mouseSensitivity = value;
        }
    }

    public void PauseGame()
    {
        isPaused = true;
        Time.timeScale = 0f;
        
        if (pauseMenuCanvas != null)
        {
            pauseMenuCanvas.SetActive(true);
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        PlayerMovement pm = FindObjectOfType<PlayerMovement>();
        if (pm != null) pm.enabled = false;

        MouseLook ml = FindObjectOfType<MouseLook>();
        if (ml != null) ml.enabled = false;
    }

    public void ResumeGame()
    {
        PlaySound(resumeClickSound);
        isPaused = false;
        Time.timeScale = 1f;

        if (pauseMenuCanvas != null)
        {
            pauseMenuCanvas.SetActive(false);
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        PlayerMovement pm = FindObjectOfType<PlayerMovement>();
        if (pm != null) pm.enabled = true;

        MouseLook ml = FindObjectOfType<MouseLook>();
        if (ml != null) ml.enabled = true;
    }

    public void SaveAndQuitGame()
    {
        PlaySound(saveQuitClickSound);
        PlayerMovement pm = FindObjectOfType<PlayerMovement>();
        MouseLook ml = FindObjectOfType<MouseLook>();

        if (pm != null && ml != null)
        {
            InventorySystem inv = InventorySystem.Instance;
            HealthSystem hs = HealthSystem.Instance;
            SaveSystem.SavePlayer(pm.transform, ml.transform,
                inv?.slots, inv?.slotCounts,
                hs != null ? (int)typeof(HealthSystem).GetField("currentHealth",
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                    ?.GetValue(hs) : -1);
        }

        // Cleanup before scene load
        if (pauseMenuCanvas != null)
        {
            Destroy(pauseMenuCanvas);
        }

        Time.timeScale = 1f;
        SceneManager.LoadScene("Menu");
    }

    private void PlaySound(AudioClip clip)
    {
        if (clip != null && audioSource != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }
}
