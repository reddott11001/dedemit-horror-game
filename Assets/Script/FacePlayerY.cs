using UnityEngine;

public class FacePlayerY : MonoBehaviour
{
    [Header("Target Settings")]
    [Tooltip("Target player yang akan diikuti. Jika kosong, otomatis mencari objek dengan tag 'Player'.")]
    public Transform playerTarget;

    [Header("Settings")]
    [Tooltip("Centang jika gambar membelakangi player secara default (untuk memutar balik arah 180 derajat).")]
    public bool invertFacing = false;

    void Start()
    {
        // Cari player secara otomatis jika belum di-assign di Inspector
        if (playerTarget == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                playerTarget = playerObj.transform;
            }
            else if (Camera.main != null)
            {
                playerTarget = Camera.main.transform;
            }
        }
    }

    void LateUpdate()
    {
        if (playerTarget == null) return;

        // Ambil posisi player
        Vector3 targetPosition = playerTarget.position;

        // KUNCI posisi Y: Samakan tinggi Y target dengan tinggi Y objek ini
        // Hal ini membuat objek HANYA berputar pada sumbu Y (horizontal)
        targetPosition.y = transform.position.y;

        // Hitung arah dari objek ini ke posisi player
        Vector3 direction = targetPosition - transform.position;

        // Jika gambar menghadap ke belakang secara default, balikkan arahnya
        if (invertFacing)
        {
            direction = -direction;
        }

        // Terapkan rotasi
        if (direction != Vector3.zero)
        {
            transform.rotation = Quaternion.LookRotation(direction);
        }
    }
}
