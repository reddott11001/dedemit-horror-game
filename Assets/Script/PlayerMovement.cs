using UnityEngine;
using UnityEngine.UI;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    public CharacterController controller;
    public float walkSpeed = 12f;
    public float sprintSpeed = 20f;

    [Header("Sprint & Stamina")]
    public float maxStamina = 100f;
    public float staminaDrain = 15f;
    public float staminaRegen = 25f;
    public float staminaDelay = 0.5f;

    [Header("Footstep Sound")]
    public AudioClip[] footstepSounds;
    public float walkInterval = 0.5f;
    public float sprintInterval = 0.35f;
    public float walkPitch = 1f;
    public float sprintPitch = 1.2f;
    public float pitchVariation = 0.1f;
    public float volumeMultiplier = 1f;
    public float fadeSpeed = 8f;

    [Header("Jump & Gravity")]
    public float jumpHeight = 3f;
    public float gravity = -9.81f;

    [Header("View Bobbing")]
    public bool viewBobbingEnabled = true;
    public float bobbingAmount = 0.05f;
    public float bobbingSpeed = 10f;
    public float sprintBobbingMultiplier = 1.5f;

    [Header("Camera")]
    public Transform playerCamera;

    private Vector3 velocity;
    private float currentStamina;
    private float staminaTimer;
    private bool isSprinting;
    private Image staminaFill;
    private GameObject staminaBar;
    private RectTransform fillRect;
    private float barTimer;
    private AudioSource footstepAudio;
    private float footstepTimer;
    private float bobbingTimer;
    private Vector3 defaultCameraPos;

    void Start()
    {
        currentStamina = maxStamina;
        footstepAudio = GetComponent<AudioSource>();
        if (footstepAudio == null) footstepAudio = gameObject.AddComponent<AudioSource>();
        footstepAudio.playOnAwake = false;
        footstepAudio.spatialBlend = 0;

        if (playerCamera != null)
        {
            // Pengaman: Jika posisi awal kamera di bawah (misal di kaki 0,0,0), paksa ke tinggi kepala standar (1.6f)
            if (playerCamera.localPosition.y < 0.2f)
            {
                playerCamera.localPosition = new Vector3(playerCamera.localPosition.x, 1.6f, playerCamera.localPosition.z);
            }
            defaultCameraPos = playerCamera.localPosition;
        }

        // position sesuai scene editor — tidak load dari save

        CreateStaminaBar();
    }

    void Update()
    {
        bool grounded = controller.isGrounded;

        if (grounded && velocity.y < 0)
            velocity.y = -2f;

        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");
        Vector3 move = transform.right * x + transform.forward * z;
        if (move.magnitude > 1) move.Normalize();

        isSprinting = Input.GetKey(KeyCode.LeftShift) && move.magnitude > 0 && currentStamina > 0;

        float speed = isSprinting ? sprintSpeed : walkSpeed;
        Vector3 horizontalMove = move * speed;

        if (Input.GetKeyDown(KeyCode.Space) && grounded)
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);

        velocity.y += gravity * Time.deltaTime;

        Vector3 totalMove = horizontalMove * Time.deltaTime + velocity * Time.deltaTime;
        controller.Move(totalMove);

        HandleStamina();
        HandleFootstep(grounded);
        HandleViewBobbing(grounded);
    }

    void HandleStamina()
    {
        if (isSprinting)
        {
            currentStamina -= staminaDrain * Time.deltaTime;
            currentStamina = Mathf.Max(currentStamina, 0);
            staminaTimer = 0;
            barTimer = 2f;
        }
        else
        {
            staminaTimer += Time.deltaTime;
            if (staminaTimer >= staminaDelay)
            {
                currentStamina += staminaRegen * Time.deltaTime;
                currentStamina = Mathf.Min(currentStamina, maxStamina);
            }
            barTimer -= Time.deltaTime;
        }

        if (staminaFill != null)
        {
            float pct = currentStamina / maxStamina;
            fillRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, 400 * pct);
            staminaBar.SetActive(isSprinting || currentStamina < maxStamina);
        }
    }

    void HandleFootstep(bool grounded)
    {
        if (footstepAudio == null || footstepSounds == null || footstepSounds.Length == 0)
            return;

        Vector3 horizontalVelocity = new Vector3(controller.velocity.x, 0, controller.velocity.z);
        float actualSpeed = horizontalVelocity.magnitude;
        
        bool isActuallyMoving = actualSpeed > 0.1f;
        float targetVolume = (isActuallyMoving && grounded) ? volumeMultiplier : 0f;
        
        footstepAudio.volume = Mathf.Lerp(footstepAudio.volume, targetVolume, Time.deltaTime * fadeSpeed);
        
        if (!isActuallyMoving || !grounded)
        {
            footstepTimer = 0;
            return;
        }

        footstepTimer -= Time.deltaTime;
        if (footstepTimer <= 0)
        {
            AudioClip clip = footstepSounds[Random.Range(0, footstepSounds.Length)];
            float basePitch = isSprinting ? sprintPitch : walkPitch;
            footstepAudio.pitch = basePitch + Random.Range(-pitchVariation, pitchVariation);
            footstepAudio.PlayOneShot(clip);
            footstepTimer = isSprinting ? sprintInterval : walkInterval;
        }
    }

    void HandleViewBobbing(bool grounded)
    {
        if (!viewBobbingEnabled || playerCamera == null)
            return;

        Vector3 horizontalVelocity = new Vector3(controller.velocity.x, 0, controller.velocity.z);
        float actualSpeed = horizontalVelocity.magnitude;
        bool isActuallyMoving = actualSpeed > 0.1f && grounded;

        if (isActuallyMoving)
        {
            float speed = isSprinting ? bobbingSpeed * sprintBobbingMultiplier : bobbingSpeed;
            bobbingTimer += Time.deltaTime * speed;
            
            float bobbingY = Mathf.Sin(bobbingTimer) * bobbingAmount;
            playerCamera.localPosition = defaultCameraPos + new Vector3(0, bobbingY, 0);
        }
        else
        {
            bobbingTimer = 0;
            playerCamera.localPosition = Vector3.Lerp(playerCamera.localPosition, defaultCameraPos, Time.deltaTime * 10f);
        }
    }

    void CreateStaminaBar()
    {
        GameObject canvasObj = new GameObject("StaminaCanvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        
        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        scaler.referencePixelsPerUnit = 100f;
        
        canvasObj.AddComponent<GraphicRaycaster>();

        staminaBar = new GameObject("StaminaBar");
        staminaBar.transform.SetParent(canvas.transform, false);

        RectTransform barRect = staminaBar.AddComponent<RectTransform>();
        barRect.anchorMin = new Vector2(0.5f, 0.5f); // Tengah-Tengah Layar
        barRect.anchorMax = new Vector2(0.5f, 0.5f); // Tengah-Tengah Layar
        barRect.pivot = new Vector2(0.5f, 0.5f); // Pivot Tengah
        barRect.sizeDelta = new Vector2(400, 18);
        barRect.anchoredPosition = new Vector2(0, 0f); // Tepat di pusat tengah layar

        Image bg = staminaBar.AddComponent<Image>();
        bg.color = new Color(0.15f, 0.15f, 0.15f, 0.9f);

        GameObject fillObj = new GameObject("Fill");
        fillObj.transform.SetParent(staminaBar.transform, false);

        fillRect = fillObj.AddComponent<RectTransform>();
        fillRect.anchorMin = new Vector2(0, 0);
        fillRect.anchorMax = new Vector2(0, 1);
        fillRect.pivot = new Vector2(0, 0.5f);
        fillRect.sizeDelta = new Vector2(400, 0);
        fillRect.anchoredPosition = Vector2.zero;

        staminaFill = fillObj.AddComponent<Image>();
        staminaFill.color = new Color(0.55f, 0.55f, 0.55f, 1f);

        staminaBar.SetActive(false);
    }

    public bool IsSprinting()
    {
        return isSprinting;
    }
}