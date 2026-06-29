using UnityEngine;
using System.Collections.Generic;

public class EnemySpawner : MonoBehaviour
{
    [Header("Enemy Prefabs")]
    [Tooltip("Daftar prefab musuh yang bisa di-spawn. Spawner akan memilih acak dari daftar ini.")]
    public GameObject[] enemyPrefabs;

    [Header("Spawn Settings")]
    [Tooltip("Apakah musuh langsung muncul saat game dimulai?")]
    public bool spawnOnStart = true;

    [Tooltip("Jumlah musuh yang di-spawn.")]
    public int spawnAmount = 1;

    [Tooltip("Jarak acak maksimum dari titik spawner (koordinat X dan Z).")]
    public float spawnRadius = 2f;

    [Header("Auto Replace Settings")]
    [Tooltip("Apakah spawner otomatis memunculkan musuh baru jika ada musuh dari spawner ini yang hancur (misal setelah jumpscare)?")]
    public bool autoReplaceOnDestroy = true;

    [Header("Continuous Spawn (Optional)")]
    [Tooltip("Apakah musuh akan terus di-spawn secara berkala? (Jika autoReplaceOnDestroy aktif, ini biasanya tidak diperlukan)")]
    public bool spawnRepeatedly = false;
    
    [Tooltip("Interval waktu (detik) antar spawn jika spawnRepeatedly diaktifkan.")]
    public float spawnInterval = 10f;

    [Header("Trigger Spawn (Optional)")]
    [Tooltip("Apakah spawn dipicu saat player masuk ke area trigger collider? (Objek ini harus memiliki collider dengan IsTrigger = true)")]
    public bool spawnOnTrigger = false;
    
    [Tooltip("Apakah trigger hanya berfungsi sekali saja?")]
    public bool triggerOnce = true;

    private bool hasTriggered = false;
    private float timer = 0f;
    
    // Menyimpan daftar musuh yang sedang aktif di scene dari spawner ini
    private List<GameObject> activeEnemies = new List<GameObject>();
    private static int spawnCounter = 0;

    void Start()
    {
        // Jika di-set spawn di awal game
        if (spawnOnStart && !spawnOnTrigger)
        {
            SpawnEnemies();
        }
    }

    void Update()
    {
        // 1. Cek jika ada musuh yang mati/hancur, lalu otomatis spawn musuh baru secara acak
        if (autoReplaceOnDestroy)
        {
            for (int i = activeEnemies.Count - 1; i >= 0; i--)
            {
                if (activeEnemies[i] == null)
                {
                    activeEnemies.RemoveAt(i);
                    SpawnSingleRandomEnemy();
                }
            }
        }

        // 2. Spawn berulang secara berkala jika diaktifkan (dan bukan mode trigger)
        if (spawnRepeatedly && !spawnOnTrigger)
        {
            timer += Time.deltaTime;
            if (timer >= spawnInterval)
            {
                SpawnEnemies();
                timer = 0f;
            }
        }
    }

    public void SpawnEnemies()
    {
        if (enemyPrefabs == null || enemyPrefabs.Length == 0)
        {
            Debug.LogWarning("Enemy Spawner: Tidak ada prefab musuh yang dimasukkan ke dalam daftar!");
            return;
        }

        for (int i = 0; i < spawnAmount; i++)
        {
            SpawnSingleRandomEnemy();
        }
    }

    public void SpawnSingleRandomEnemy()
    {
        if (enemyPrefabs == null || enemyPrefabs.Length == 0) return;

        // Pilih enemy secara acak dari list prefab
        int randomIndex = Random.Range(0, enemyPrefabs.Length);
        GameObject enemyPrefab = enemyPrefabs[randomIndex];

        if (enemyPrefab == null) return;

        // Hitung posisi spawn acak dalam radius di sumbu X dan Z
        Vector2 randomOffset2D = Random.insideUnitCircle * spawnRadius;
        Vector3 spawnPosition = transform.position + new Vector3(randomOffset2D.x, 0f, randomOffset2D.y);

        // Spawn musuh
        GameObject spawnedEnemy = Instantiate(enemyPrefab, spawnPosition, transform.rotation);
        spawnedEnemy.name = enemyPrefab.name + "_Spawned_" + spawnCounter;
        spawnCounter++;
        
        // Daftarkan musuh ke list pelacakan
        activeEnemies.Add(spawnedEnemy);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (spawnOnTrigger && !hasTriggered)
        {
            if (other.CompareTag("Player"))
            {
                SpawnEnemies();
                if (triggerOnce)
                {
                    hasTriggered = true;
                }
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        // Menggambar area radius spawn di scene editor agar mudah diatur ukurannya
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, spawnRadius);
    }
}
