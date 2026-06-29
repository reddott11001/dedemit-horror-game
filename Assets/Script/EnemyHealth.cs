using UnityEngine;
using UnityEngine.UI;

public class EnemyHealth : MonoBehaviour
{
    [Header("Health Settings")]
    public int maxHealth = 7;

    [Header("Health Bar UI")]
    [Tooltip("Tinggi health bar di atas kepala musuh. Atur angka ini sampai pas.")]
    public float heightOffset = 3.5f;
    public Vector2 barSize = new Vector2(120f, 14f);
    public Color healthColor = new Color(0.85f, 0.1f, 0.1f, 1f);
    public Color bgColor = new Color(0.15f, 0.15f, 0.15f, 0.85f);

    private int currentHealth;
    private Canvas worldCanvas;
    private RectTransform fillRect;
    private GameObject healthBarGO;
    private Camera mainCam;

    void Start()
    {
        currentHealth = maxHealth;
        mainCam = Camera.main;
        CreateWorldSpaceHealthBar();
    }

    void LateUpdate()
    {
        if (worldCanvas != null && mainCam != null)
        {
            Vector3 pos = transform.position;
            pos.y += heightOffset;
            worldCanvas.transform.position = pos;
            worldCanvas.transform.LookAt(worldCanvas.transform.position + mainCam.transform.forward);
        }
    }

    void CreateWorldSpaceHealthBar()
    {
        // 1. Buat Canvas World Space di atas kepala musuh
        GameObject canvasGO = new GameObject("EnemyHealthCanvas");
        worldCanvas = canvasGO.AddComponent<Canvas>();
        worldCanvas.renderMode = RenderMode.WorldSpace;
        worldCanvas.sortingOrder = 10;

        RectTransform canvasRT = canvasGO.GetComponent<RectTransform>();
        canvasRT.sizeDelta = new Vector2(barSize.x + 4f, barSize.y + 4f);
        float scale = 0.01f;
        canvasRT.localScale = new Vector3(scale, scale, scale);
        Vector3 initPos = transform.position;
        initPos.y += heightOffset;
        canvasGO.transform.position = initPos;

        // 2. Background bar (gelap)
        healthBarGO = new GameObject("HealthBarBG");
        healthBarGO.transform.SetParent(canvasGO.transform, false);
        RectTransform bgRT = healthBarGO.AddComponent<RectTransform>();
        bgRT.anchorMin = Vector2.zero;
        bgRT.anchorMax = Vector2.one;
        bgRT.offsetMin = Vector2.zero;
        bgRT.offsetMax = Vector2.zero;
        Image bgImg = healthBarGO.AddComponent<Image>();
        bgImg.color = bgColor;

        // 3. Fill bar (merah = darah)
        GameObject fillGO = new GameObject("HealthFill");
        fillGO.transform.SetParent(healthBarGO.transform, false);
        fillRect = fillGO.AddComponent<RectTransform>();
        // Anchor di kiri, pivot di kiri agar mengecil dari kanan
        fillRect.anchorMin = new Vector2(0f, 0f);
        fillRect.anchorMax = new Vector2(0f, 1f);
        fillRect.pivot = new Vector2(0f, 0.5f);
        fillRect.offsetMin = Vector2.zero;
        fillRect.offsetMax = Vector2.zero;
        fillRect.sizeDelta = new Vector2(barSize.x, 0f);
        Image fillImg = fillGO.AddComponent<Image>();
        fillImg.color = healthColor;

        UpdateHealthBar();
    }

    void UpdateHealthBar()
    {
        if (fillRect == null) return;
        float ratio = (float)currentHealth / maxHealth;
        fillRect.sizeDelta = new Vector2(barSize.x * ratio, 0f);
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        currentHealth = Mathf.Max(0, currentHealth);
        UpdateHealthBar();

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        // Hancurkan canvas health bar sebelum objek ini di-destroy
        if (worldCanvas != null)
        {
            Destroy(worldCanvas.gameObject);
        }
        Destroy(gameObject);
    }

    public int GetHealth() { return currentHealth; }

    public void RestoreState(Vector3 pos, Quaternion rot, int hp)
    {
        transform.position = pos;
        transform.rotation = rot;
        currentHealth = Mathf.Min(hp, maxHealth);
        UpdateHealthBar();
    }

    void OnDestroy()
    {
        // Bersihkan canvas jika musuh dihancurkan dari luar (misal jumpscare)
        if (worldCanvas != null)
        {
            Destroy(worldCanvas.gameObject);
        }
    }
}
