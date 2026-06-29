using UnityEngine;

[ExecuteInEditMode]
public class PlayerSetup : MonoBehaviour
{
    [Header("Auto Setup")]
    [Tooltip("Centang untuk auto-setup saat Play")]
    public bool autoSetupOnPlay = true;
    
    [Header("References")]
    public CharacterController characterController;
    public Transform playerCamera;
    public PlayerMovement playerMovement;
    public MouseLook mouseLook;

    void Start()
    {
        if (autoSetupOnPlay && Application.isPlaying)
        {
            SetupPlayer();
        }
    }

    [ContextMenu("Auto Setup Player")]
    public void SetupPlayer()
    {
        Debug.Log("=== PLAYER SETUP STARTED ===");
        
        // 1. Set Tag
        if (tag != "Player")
        {
            tag = "Player";
            Debug.Log("[OK] Set tag to 'Player'");
        }

        // 2. Remove Rigidbody (conflicts with CharacterController)
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            DestroyImmediate(rb);
            Debug.Log("[OK] Removed Rigidbody (conflicts with CharacterController)");
        }

        // 3. Find/Create CharacterController
        if (characterController == null)
            characterController = GetComponent<CharacterController>();
        
        if (characterController == null)
        {
            characterController = gameObject.AddComponent<CharacterController>();
            characterController.height = 2f;
            characterController.radius = 0.5f;
            characterController.center = new Vector3(0, 1f, 0);
            Debug.Log("[OK] Added CharacterController");
        }

        // 4. Find/Create Camera
        if (playerCamera == null)
        {
            playerCamera = GetComponentInChildren<Camera>()?.transform;
            
            if (playerCamera == null)
            {
                GameObject camObj = new GameObject("PlayerCamera");
                camObj.transform.SetParent(transform, false);
                camObj.transform.localPosition = new Vector3(0, 1.6f, 0);
                playerCamera = camObj.transform;
                
                Camera cam = camObj.AddComponent<Camera>();
                cam.tag = "MainCamera";
                camObj.AddComponent<AudioListener>();
                Debug.Log("[OK] Created PlayerCamera");
            }
        }

        // 5. Find/Add PlayerMovement
        if (playerMovement == null)
            playerMovement = GetComponent<PlayerMovement>();
        
        if (playerMovement == null)
        {
            playerMovement = gameObject.AddComponent<PlayerMovement>();
            Debug.Log("[OK] Added PlayerMovement");
        }

        // 6. Setup PlayerMovement references
        playerMovement.controller = characterController;
        playerMovement.playerCamera = playerCamera;
        Debug.Log("[OK] Set PlayerMovement references");

        // 7. Find/Add MouseLook on Camera
        if (mouseLook == null)
            mouseLook = playerCamera.GetComponent<MouseLook>();
        
        if (mouseLook == null)
        {
            mouseLook = playerCamera.gameObject.AddComponent<MouseLook>();
            Debug.Log("[OK] Added MouseLook to camera");
        }

        // 8. Setup MouseLook references
        mouseLook.playerBody = transform;
        Debug.Log("[OK] Set MouseLook.playerBody");

        // 9. Ensure camera is child of player
        if (playerCamera.parent != transform)
        {
            playerCamera.SetParent(transform, true);
            Debug.Log("[OK] Parented camera to player");
        }

        Debug.Log("=== PLAYER SETUP COMPLETED ===");
        Debug.Log("Player should now work correctly!");
    }

    [ContextMenu("Check Setup Status")]
    public void CheckSetup()
    {
        Debug.Log("=== SETUP STATUS CHECK ===");
        
        bool allGood = true;

        if (tag != "Player")
        {
            Debug.LogError("[FAIL] Tag is not 'Player'");
            allGood = false;
        }
        else
            Debug.Log("[OK] Tag is 'Player'");

        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            Debug.LogError("[FAIL] Has Rigidbody (CONFLICTS with CharacterController!)");
            allGood = false;
        }
        else
            Debug.Log("[OK] No Rigidbody (good)");

        if (GetComponent<CharacterController>() == null)
        {
            Debug.LogError("[FAIL] No CharacterController");
            allGood = false;
        }
        else
            Debug.Log("[OK] Has CharacterController");

        if (GetComponent<PlayerMovement>() == null)
        {
            Debug.LogError("[FAIL] No PlayerMovement script");
            allGood = false;
        }
        else
            Debug.Log("[OK] Has PlayerMovement");

        Transform cam = GetComponentInChildren<Camera>()?.transform;
        if (cam == null)
        {
            Debug.LogError("[FAIL] No Camera found");
            allGood = false;
        }
        else
        {
            Debug.Log("[OK] Has Camera");
            
            if (cam.GetComponent<MouseLook>() == null)
            {
                Debug.LogError("[FAIL] Camera has no MouseLook script");
                allGood = false;
            }
            else
                Debug.Log("[OK] Camera has MouseLook");
        }

        if (allGood)
            Debug.Log("=== ALL CHECKS PASSED ===");
        else
            Debug.Log("=== SOME CHECKS FAILED - Run 'Auto Setup Player' ===");
    }
}
