using UnityEngine;

public class TeleportTrigger : MonoBehaviour
{
    [Header("Teleport Settings")]
    [Tooltip("Target objek tujuan teleportasi. Jika dikosongkan, script akan otomatis mencari objek bernama 'Spawn' atau 'spawn'.")]
    public Transform destination;

    [Tooltip("Nama objek tujuan di scene jika Transform 'destination' di atas kosong.")]
    public string destinationObjectName = "Spawn";

    void Start()
    {
        // Pastikan objek ini memiliki Collider Trigger
        Collider col = GetComponent<Collider>();
        if (col == null)
        {
            col = gameObject.AddComponent<BoxCollider>();
        }
        col.isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        // Deteksi jika yang menyentuh adalah player
        if (other.CompareTag("Player"))
        {
            Transform targetDest = destination;

            // Jika destination kosong, cari objek berdasarkan nama
            if (targetDest == null)
            {
                // Coba cari nama persis (misal 'Spawn')
                GameObject spawnObj = GameObject.Find(destinationObjectName);
                
                // Jika tidak ketemu, coba cari variasi huruf kecil ('spawn')
                if (spawnObj == null)
                {
                    spawnObj = GameObject.Find(destinationObjectName.ToLower());
                }
                
                // Jika masih tidak ketemu, coba cari variasi huruf besar ('SPAWN')
                if (spawnObj == null)
                {
                    spawnObj = GameObject.Find(destinationObjectName.ToUpper());
                }

                if (spawnObj != null)
                {
                    targetDest = spawnObj.transform;
                }
            }

            if (targetDest != null)
            {
                TeleportPlayer(other.gameObject, targetDest);
            }
            else
            {
                Debug.LogWarning("TeleportTrigger: Objek tujuan teleportasi '" + destinationObjectName + "' tidak ditemukan di scene!");
            }
        }
    }

    private void TeleportPlayer(GameObject player, Transform targetDest)
    {
        // Nonaktifkan CharacterController terlebih dahulu (wajib untuk CC agar posisi berubah)
        CharacterController cc = player.GetComponent<CharacterController>();
        if (cc != null)
        {
            cc.enabled = false;
        }

        // Ubah posisi dan rotasi player ke target tujuan
        player.transform.position = targetDest.position;
        player.transform.rotation = targetDest.rotation;

        // Aktifkan kembali CharacterController
        if (cc != null)
        {
            cc.enabled = true;
        }
        
        Debug.Log("TeleportTrigger: Player berhasil diteleportasi ke " + targetDest.name);
    }
}
