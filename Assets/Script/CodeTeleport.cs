using UnityEngine;
using UnityEngine.UI;

public class CodeTeleport : MonoBehaviour
{
    public Transform targetObject;
    public string correctCode = "Waifu";

    private GameObject canvasGO;
    private InputField inputField;
    private bool isOpen;
    private PlayerMovement pm;
    private MouseLook ml;

    void Start()
    {
        pm = GetComponent<PlayerMovement>();
        ml = GetComponentInChildren<MouseLook>();

        CreateUI();
    }

    void CreateUI()
    {
        canvasGO = new GameObject("CodeCanvas");
        Canvas c = canvasGO.AddComponent<Canvas>();
        c.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasGO.AddComponent<CanvasScaler>();
        canvasGO.AddComponent<GraphicRaycaster>();
        canvasGO.SetActive(false);

        GameObject bg = new GameObject("CodeBg");
        bg.transform.SetParent(canvasGO.transform, false);
        Image bgImg = bg.AddComponent<Image>();
        bgImg.color = new Color(0, 0, 0, 0.8f);
        RectTransform bgRt = bg.GetComponent<RectTransform>();
        bgRt.anchorMin = Vector2.zero;
        bgRt.anchorMax = Vector2.one;
        bgRt.offsetMin = Vector2.zero;
        bgRt.offsetMax = Vector2.zero;

        GameObject inputObj = new GameObject("CodeInput");
        inputObj.transform.SetParent(canvasGO.transform, false);
        RectTransform inputRt = inputObj.AddComponent<RectTransform>();
        inputRt.sizeDelta = new Vector2(400, 50);
        inputRt.anchoredPosition = Vector2.zero;

        Image inputImg = inputObj.AddComponent<Image>();
        inputImg.color = Color.white;

        GameObject textObj = new GameObject("Text");
        textObj.transform.SetParent(inputObj.transform, false);
        Text placeholder = textObj.AddComponent<Text>();
        placeholder.text = "Masukkan kode...";
        placeholder.font = GetFont();
        placeholder.fontSize = 20;
        placeholder.color = Color.gray;
        placeholder.alignment = TextAnchor.MiddleCenter;
        RectTransform textRt = textObj.GetComponent<RectTransform>();
        textRt.anchorMin = Vector2.zero;
        textRt.anchorMax = Vector2.one;
        textRt.offsetMin = Vector2.zero;
        textRt.offsetMax = Vector2.zero;

        GameObject inputTextObj = new GameObject("InputText");
        inputTextObj.transform.SetParent(inputObj.transform, false);
        Text inputText = inputTextObj.AddComponent<Text>();
        inputText.font = GetFont();
        inputText.fontSize = 20;
        inputText.color = Color.black;
        inputText.alignment = TextAnchor.MiddleCenter;
        inputText.supportRichText = false;
        RectTransform inputTextRt = inputTextObj.GetComponent<RectTransform>();
        inputTextRt.anchorMin = Vector2.zero;
        inputTextRt.anchorMax = Vector2.one;
        inputTextRt.offsetMin = Vector2.zero;
        inputTextRt.offsetMax = Vector2.zero;

        inputField = inputObj.AddComponent<InputField>();
        inputField.textComponent = inputText;
        inputField.placeholder = placeholder;
        inputField.characterLimit = 20;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
        {
            if (isOpen)
            {
                SubmitCode();
                CloseUI();
            }
            else
            {
                OpenUI();
            }
        }

        if (isOpen && Input.GetKeyDown(KeyCode.Escape))
        {
            CloseUI();
        }
    }

    void OpenUI()
    {
        isOpen = true;
        canvasGO.SetActive(true);
        inputField.text = "";
        inputField.ActivateInputField();

        if (pm != null) pm.enabled = false;
        if (ml != null) ml.enabled = false;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void CloseUI()
    {
        isOpen = false;
        canvasGO.SetActive(false);

        if (pm != null) pm.enabled = true;
        if (ml != null) ml.enabled = true;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void SubmitCode()
    {
        string code = inputField.text.Trim();

        if (code.Equals(correctCode, System.StringComparison.OrdinalIgnoreCase))
        {
        if (targetObject != null)
        {
            CharacterController cc = GetComponent<CharacterController>();
            if (cc != null) cc.enabled = false;
            transform.position = targetObject.position;
            if (cc != null) cc.enabled = true;
        }
        }
    }

    Font GetFont()
    {
        Font f = Resources.GetBuiltinResource<Font>("Arial.ttf");
        if (f == null) f = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        return f;
    }
}
