using UnityEngine;
using UnityEngine.UI;

public class LeverController : MonoBehaviour
{
    [Header("Linked Door")]
    [Tooltip("Pintu terkunci yang akan dipengaruhi oleh tuas ini.")]
    public LockedDoorController targetDoor;

    [Header("Interaction Settings")]
    public float interactDistance = 2f;
    public float rotateSpeed = 5f;

    private bool isActive = false;
    public bool IsActive { get { return isActive; } }

    public void RestoreState(bool active)
    {
        isActive = active;
        if (isActive)
            targetRotation = startRotation * Quaternion.Euler(0, 0, -180f);
        else
            targetRotation = startRotation;
        transform.localRotation = targetRotation;
    }
    private bool playerNearby = false;
    private Transform player;

    private Quaternion startRotation;
    private Quaternion targetRotation;

    private Canvas canvas;
    private GameObject promptUI;

    void Start()
    {
        startRotation = transform.localRotation;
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
            ToggleLever();
        }

        // Animasikan rotasi tuas secara halus
        transform.localRotation = Quaternion.Slerp(transform.localRotation, targetRotation, Time.deltaTime * rotateSpeed);
    }

    void ToggleLever()
    {
        if (targetDoor == null)
        {
            Debug.LogWarning($"Tuas '{gameObject.name}' belum dihubungkan ke pintu LockedDoorController!");
            return;
        }

        isActive = !isActive;

        if (isActive)
        {
            // Rotasi Z dikurangi 180 derajat
            targetRotation = startRotation * Quaternion.Euler(0, 0, -180f);
            targetDoor.ChangeLeverCount(1);
        }
        else
        {
            // Rotasi Z dikembalikan ke posisi semula (+180 derajat kembali)
            targetRotation = startRotation;
            targetDoor.ChangeLeverCount(-1);
        }
    }

    void CreatePromptUI()
    {
        GameObject canvasObj = new GameObject("LeverPromptCanvas");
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
        text.color = new Color(0.55f, 0f, 0f, 1f); // Merah darah
        text.alignment = TextAnchor.MiddleCenter;
        text.fontStyle = FontStyle.Bold;

        promptUI.SetActive(false);
    }
}
