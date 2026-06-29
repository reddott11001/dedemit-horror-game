using UnityEngine;

[DefaultExecutionOrder(100)]
public class PlayerSpawner : MonoBehaviour
{
    public bool autoCreateGround = true;

    void Start()
    {
        CharacterController cc = GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;

        EnsureGround();

        if (SaveSystem.HasSaveData())
        {
            Transform cam = transform.Find("Camera");
            if (cam == null)
            {
                cam = GetComponentInChildren<Camera>()?.transform;
            }
            SaveSystem.LoadPlayer(transform, cam);
        }

        if (cc != null) cc.enabled = true;
    }

    void EnsureGround()
    {
        if (!autoCreateGround) return;
        if (GameObject.Find("Ground") != null) return;

        var g = GameObject.CreatePrimitive(PrimitiveType.Cube);
        g.name = "Ground";
        g.transform.position = new Vector3(0, -0.05f, 0);
        g.transform.localScale = new Vector3(500, 0.1f, 500);
    }
}
