using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuManager : MonoBehaviour
{
    [Header("Custom Button Images (kosongkan = pakai default)")]
    public Sprite playButtonImage;
    public Sprite exitButtonImage;
    public Sprite newGameButtonImage;
    public Sprite resumeButtonImage;
    public Sprite backButtonImage;
    public Sprite creditsButtonImage;

    [Header("Button Size & Position")]
    public Vector2 buttonSize = new Vector2(200, 60);
    public float buttonSpacing = 10f;
    public Vector2 panelPosition = Vector2.zero;

    [Header("Sound")]
    public AudioClip[] buttonClickSounds;

    private AudioSource audioSource;
    private GameObject btnPlay;
    private GameObject btnExit;
    private GameObject btnNewGame;
    private GameObject btnResume;
    private GameObject btnBack;
    private GameObject btnCredits;
    private GameObject creditsOverlay;

    void Start()
    {
        // Membuka kunci kursor agar bisa mengeklik UI menu
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();

        CreateMenuUI();
    }

    void PlayClick()
    {
        if (audioSource == null || buttonClickSounds == null || buttonClickSounds.Length == 0) return;
        AudioClip clip = buttonClickSounds[Random.Range(0, buttonClickSounds.Length)];
        audioSource.PlayOneShot(clip);
    }

    void CreateMenuUI()
    {
        // Selalu buat Canvas baru khusus untuk Menu agar tidak membajak Canvas sisa dari gameplay scene
        GameObject canvasObj = new GameObject("MenuCanvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 10;
        
        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        scaler.referencePixelsPerUnit = 100f;
        
        canvasObj.AddComponent<GraphicRaycaster>();

        GameObject panel = new GameObject("MenuPanel");
        panel.transform.SetParent(canvas.transform, false);
        RectTransform panelRect = panel.AddComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(0.5f, 0.3f);
        panelRect.anchorMax = new Vector2(0.5f, 0.5f);
        panelRect.pivot = new Vector2(0.5f, 0.5f);
        panelRect.sizeDelta = new Vector2(250, 200);
        panelRect.anchoredPosition = panelPosition;

        VerticalLayoutGroup layout = panel.AddComponent<VerticalLayoutGroup>();
        layout.spacing = buttonSpacing;
        layout.childAlignment = TextAnchor.MiddleCenter;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = false;

        btnPlay = CreateButton(panel.transform, "Btn_Play", "PLAY", playButtonImage, OnPlayClicked);
        btnExit = CreateButton(panel.transform, "Btn_Exit", "EXIT", exitButtonImage, QuitGame);
        btnCredits = CreateButton(panel.transform, "Btn_Credits", "CREDITS", creditsButtonImage, OnCredits);
        btnNewGame = CreateButton(panel.transform, "Btn_NewGame", "NEW GAME", newGameButtonImage, OnNewGame);
        btnResume = CreateButton(panel.transform, "Btn_Resume", "RESUME", resumeButtonImage, OnResume);
        btnBack = CreateButton(panel.transform, "Btn_Back", "BACK", backButtonImage, OnBack);

        btnNewGame.SetActive(false);
        btnResume.SetActive(false);
        btnBack.SetActive(false);

        CreateCreditsOverlay(canvas);
    }

    GameObject CreateButton(Transform parent, string name, string label, Sprite customImage, UnityEngine.Events.UnityAction onClick)
    {
        GameObject btnObj = new GameObject(name);
        btnObj.transform.SetParent(parent, false);

        Image img = btnObj.AddComponent<Image>();

        if (customImage != null)
        {
            img.sprite = customImage;
            img.preserveAspect = true;
        }
        else
        {
            Color gray = new Color(0.5f, 0.5f, 0.5f, 1f);
            img.color = gray;
        }

        if (customImage == null)
        {
            LayoutElement le = btnObj.AddComponent<LayoutElement>();
            le.preferredHeight = 60;
        }

        Button btn = btnObj.AddComponent<Button>();
        btn.targetGraphic = img;

        if (customImage == null)
        {
            ColorBlock cb = btn.colors;
            cb.normalColor = new Color(0.5f, 0.5f, 0.5f);
            cb.highlightedColor = new Color(0.6f, 0.6f, 0.6f);
            cb.pressedColor = new Color(0.4f, 0.4f, 0.4f);
            cb.disabledColor = new Color(0.3f, 0.3f, 0.3f, 0.5f);
            btn.colors = cb;

            GameObject textObj = new GameObject("Text");
            textObj.transform.SetParent(btnObj.transform, false);

            Text btnText = textObj.AddComponent<Text>();
            btnText.text = label;
            btnText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            btnText.fontSize = 22;
            btnText.color = new Color(0.55f, 0f, 0f, 1f);
            btnText.fontStyle = FontStyle.Bold;
            btnText.alignment = TextAnchor.MiddleCenter;

            RectTransform textRect = textObj.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;
        }

        btn.onClick.AddListener(onClick);

        RectTransform btnRect = btnObj.GetComponent<RectTransform>();
        btnRect.sizeDelta = buttonSize;

        return btnObj;
    }

    void OnPlayClicked()
    {
        PlayClick();
        btnPlay.SetActive(false);
        btnExit.SetActive(false);
        btnCredits.SetActive(false);
        btnNewGame.SetActive(true);
        btnBack.SetActive(true);
        btnResume.SetActive(SaveSystem.HasSaveData());
    }

    void OnNewGame()
    {
        PlayClick();
        SaveSystem.ClearSave();
        SceneManager.LoadScene("Scene1");
    }

    void OnResume()
    {
        PlayClick();
        SceneManager.LoadScene("SampleScene");
    }

    void OnBack()
    {
        PlayClick();
        btnPlay.SetActive(true);
        btnExit.SetActive(true);
        btnCredits.SetActive(true);
        btnNewGame.SetActive(false);
        btnResume.SetActive(false);
        btnBack.SetActive(false);
    }

    void OnCredits()
    {
        PlayClick();
        if (creditsOverlay != null)
            creditsOverlay.SetActive(true);
    }

    void CreateCreditsOverlay(Canvas parentCanvas)
    {
        creditsOverlay = new GameObject("CreditsOverlay");
        creditsOverlay.transform.SetParent(parentCanvas.transform, false);

        RectTransform overlayRect = creditsOverlay.AddComponent<RectTransform>();
        overlayRect.anchorMin = Vector2.zero;
        overlayRect.anchorMax = Vector2.one;
        overlayRect.offsetMin = Vector2.zero;
        overlayRect.offsetMax = Vector2.zero;

        Image bg = creditsOverlay.AddComponent<Image>();
        bg.color = Color.black;

        GameObject creditTextObj = new GameObject("CreditText");
        creditTextObj.transform.SetParent(creditsOverlay.transform, false);

        Text creditText = creditTextObj.AddComponent<Text>();
        creditText.text = "CREDIT\n\n" +
            "-Prototype Original-\n\n" +
            "Game Designer: Abdillah, Faikhaa.\n" +
            "2D Game Artist: Faikhaa, Vieri, Diandra.\n" +
            "3D Game Artist: Rezy, Vieri, Diandra, Kenjiro, Abdillah.\n" +
            "Sound Designer: Rezy, Abdillah, Diandra.\n" +
            "Game Programmer: Kenjiro, Vieri.\n" +
            "Map Designer: Faikhaa, Kenjiro.\n" +
            "Story: Abdillah, Faikhaa.\n" +
            "Game Tester: Kenjiro.\n" +
            "Project Manager: Abdillah.\n\n" +
            "-Game Final-\n\n" +
            "This project is finished by: Faa'iq/@Reddott11001. (All Roles)\n\n" +
            "Dedemit, 2026.\n\n" +
            "Thank you for playing.\n\n" +
            "© Reddott11001";
        creditText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (creditText.font == null)
            creditText.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        creditText.fontSize = 26;
        creditText.color = Color.white;
        creditText.alignment = TextAnchor.MiddleCenter;
        creditText.fontStyle = FontStyle.Normal;

        RectTransform textRect = creditTextObj.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = new Vector2(100, 100);
        textRect.offsetMax = new Vector2(-100, -100);

        GameObject backBtnObj = CreateButton(creditsOverlay.transform, "Btn_CreditsBack", "Back", backButtonImage, OnCreditsBack);
        RectTransform backRect = backBtnObj.GetComponent<RectTransform>();
        backRect.anchorMin = new Vector2(1, 0);
        backRect.anchorMax = new Vector2(1, 0);
        backRect.pivot = new Vector2(1, 0);
        backRect.anchoredPosition = new Vector2(-30, 30);
        backRect.sizeDelta = new Vector2(160, 50);

        creditsOverlay.SetActive(false);
    }

    void OnCreditsBack()
    {
        PlayClick();
        if (creditsOverlay != null)
            creditsOverlay.SetActive(false);
    }

    void QuitGame()
    {
        PlayClick();
        Application.Quit();
    }
}