using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Slideshow : MonoBehaviour
{
    [Header("Slide Content")]
    public string[] slides = new string[] { "Slide 1", "Slide 2", "Slide 3" };

    [Header("Text Settings")]
    public int fontSize = 36;
    public Font font;
    public TextAnchor alignment = TextAnchor.MiddleCenter;

    private int currentIndex = 0;
    private Text slideText;

    void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        GameObject canvasObj = new GameObject("SlideshowCanvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;

        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);

        canvasObj.AddComponent<GraphicRaycaster>();

        GameObject bgObj = new GameObject("BlackBackground");
        bgObj.transform.SetParent(canvasObj.transform, false);
        RectTransform bgRt = bgObj.AddComponent<RectTransform>();
        bgRt.anchorMin = Vector2.zero;
        bgRt.anchorMax = Vector2.one;
        bgRt.offsetMin = Vector2.zero;
        bgRt.offsetMax = Vector2.zero;
        Image bgImg = bgObj.AddComponent<Image>();
        bgImg.color = Color.black;

        GameObject textObj = new GameObject("SlideText");
        textObj.transform.SetParent(canvasObj.transform, false);
        RectTransform textRt = textObj.AddComponent<RectTransform>();
        textRt.anchorMin = Vector2.zero;
        textRt.anchorMax = Vector2.one;
        textRt.offsetMin = new Vector2(100, 100);
        textRt.offsetMax = new Vector2(-100, -100);

        slideText = textObj.AddComponent<Text>();
        if (font != null)
            slideText.font = font;
        else
        {
            slideText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (slideText.font == null)
                slideText.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        }
        slideText.fontSize = fontSize;
        slideText.color = Color.white;
        slideText.alignment = alignment;

        GameObject hintObj = new GameObject("SkipHint");
        hintObj.transform.SetParent(canvasObj.transform, false);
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

        ShowSlide(0);
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (currentIndex < slides.Length - 1)
            {
                currentIndex++;
                ShowSlide(currentIndex);
            }
            else
            {
                SceneManager.LoadScene("SampleScene");
            }
        }
    }

    void ShowSlide(int index)
    {
        if (index >= 0 && index < slides.Length)
            slideText.text = slides[index];
    }
}
