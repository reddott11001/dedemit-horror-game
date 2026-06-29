using UnityEngine;
using UnityEngine.UI;

public class DoorController : MonoBehaviour
{
    public float interactDistance = 2f;
    public float rotateSpeed = 3f;

    [Header("Open Rotation")]
    [Tooltip("Sudut rotasi Y (derajat) saat pintu terbuka. Positif = buka ke kanan, negatif = buka ke kiri.")]
    public float openAngleY = 90f;

    private bool isOpen = false;
    private bool playerNearby = false;
    private Transform player;

    private Vector3 startPosition;
    private Quaternion startRotation;

    private Vector3 targetPosition;
    private Quaternion targetRotation;

    private Canvas canvas;
    private GameObject promptUI;

    void Start()
    {
        startPosition = transform.position;
        startRotation = transform.rotation;

        targetPosition = startPosition;
        targetRotation = startRotation;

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
            ToggleDoor();
        }

        transform.position = Vector3.Lerp(transform.position, targetPosition, Time.deltaTime * rotateSpeed);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * rotateSpeed);
    }

    void ToggleDoor()
    {
        isOpen = !isOpen;

        if (isOpen)
        {
            targetRotation = startRotation * Quaternion.Euler(0, openAngleY, 0);
            targetPosition = startPosition + new Vector3(1.275f, 0, 1.35f);
        }
        else
        {
            targetPosition = startPosition;
            targetRotation = startRotation;
        }
    }

    void CreatePromptUI()
    {
        GameObject canvasObj = new GameObject("DoorPromptCanvas");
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
        bgRect.sizeDelta = new Vector2(200, 50);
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
        text.text = "Press E";
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = 28;
        text.color = new Color(0.55f, 0f, 0f, 1f);
        text.alignment = TextAnchor.MiddleCenter;
        text.fontStyle = FontStyle.Bold;

        promptUI.SetActive(false);
    }
}
