using UnityEngine;
using UnityEngine.UI;

public class CopyrightWatermark : MonoBehaviour
{
    void Start()
    {
        GameObject canvasObj = new GameObject("CopyrightCanvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 999;

        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);

        canvasObj.AddComponent<GraphicRaycaster>();

        GameObject textObj = new GameObject("WatermarkText");
        textObj.transform.SetParent(canvasObj.transform, false);

        Text watermark = textObj.AddComponent<Text>();
        watermark.text = "© Reddott11001";
        watermark.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (watermark.font == null)
            watermark.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        watermark.fontSize = 16;
        watermark.fontStyle = FontStyle.Normal;
        Color c = Color.white;
        c.a = 0.4f;
        watermark.color = c;
        watermark.alignment = TextAnchor.UpperRight;

        RectTransform rt = textObj.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(1, 1);
        rt.anchorMax = new Vector2(1, 1);
        rt.pivot = new Vector2(1, 1);
        rt.anchoredPosition = new Vector2(-15, -15);
        rt.sizeDelta = new Vector2(200, 30);
    }
}
