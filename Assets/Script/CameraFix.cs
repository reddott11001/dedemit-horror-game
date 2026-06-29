using UnityEngine;

public class CameraFix : MonoBehaviour
{
    [Header("Camera Settings")]
    public bool fixOnStart = true;
    public float cameraHeight = 1.6f;
    public float mouseSensitivity = 100f;

    void Start()
    {
        if (fixOnStart)
        {
            FixCamera();
        }
    }

    [ContextMenu("Fix Camera Now")]
    public void FixCamera()
    {
        Debug.Log("=== CAMERA FIX STARTED ===");

        // 1. Find all cameras in scene
        Camera[] allCameras = FindObjectsOfType<Camera>();
        Debug.Log($"Found {allCameras.Length} cameras in scene");

        // 2. Disable all cameras except the one we want
        foreach (Camera cam in allCameras)
        {
            if (cam.tag == "MainCamera")
            {
                Debug.Log($"[OK] Found MainCamera: {cam.gameObject.name}");
                
                // Make sure it's child of this player object
                if (cam.transform.parent != transform)
                {
                    cam.transform.SetParent(transform, true);
                    Debug.Log("[OK] Parented MainCamera to Player");
                }

                // Set local position to eye level
                cam.transform.localPosition = new Vector3(0, cameraHeight, 0);
                cam.transform.localRotation = Quaternion.identity;
                Debug.Log($"[OK] Set camera position to (0, {cameraHeight}, 0)");

                // Add MouseLook if missing
                MouseLook ml = cam.GetComponent<MouseLook>();
                if (ml == null)
                {
                    ml = cam.gameObject.AddComponent<MouseLook>();
                    Debug.Log("[OK] Added MouseLook to camera");
                }
                ml.mouseSensitivity = mouseSensitivity;
                ml.playerBody = transform;
                Debug.Log("[OK] Configured MouseLook");

                // Enable the camera
                cam.enabled = true;
                Debug.Log("[OK] Enabled MainCamera");
            }
            else
            {
                // Disable other cameras
                cam.enabled = false;
                Debug.Log($"[INFO] Disabled camera: {cam.gameObject.name}");
            }
        }

        // 3. Make sure this object has the Player tag
        if (tag != "Player")
        {
            tag = "Player";
            Debug.Log("[OK] Set tag to 'Player'");
        }

        Debug.Log("=== CAMERA FIX COMPLETED ===");
        Debug.Log("Camera should now be first-person and follow the player!");
    }

    [ContextMenu("Check Camera Status")]
    public void CheckCameraStatus()
    {
        Debug.Log("=== CAMERA STATUS CHECK ===");
        
        Camera[] allCameras = FindObjectsOfType<Camera>();
        Debug.Log($"Total cameras in scene: {allCameras.Length}");

        foreach (Camera cam in allCameras)
        {
            string status = cam.enabled ? "ENABLED" : "DISABLED";
            string parent = cam.transform.parent != null ? cam.transform.parent.name : "NONE";
            Debug.Log($"Camera: {cam.gameObject.name} | Tag: {cam.tag} | Status: {status} | Parent: {parent}");
        }

        Camera mainCam = Camera.main;
        if (mainCam != null)
        {
            Debug.Log($"[OK] MainCamera found: {mainCam.gameObject.name}");
            Debug.Log($"  Parent: {mainCam.transform.parent?.name ?? "NONE"}");
            Debug.Log($"  Local Position: {mainCam.transform.localPosition}");
            Debug.Log($"  Has MouseLook: {mainCam.GetComponent<MouseLook>() != null}");
        }
        else
        {
            Debug.LogError("[FAIL] No MainCamera found!");
        }
    }
}
