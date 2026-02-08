using UnityEngine;
using System.Collections;

public class BossManager : MonoBehaviour
{
    [Header("Referensi Bos")]
    public GameObject bossPrefab;
    public Transform spawnLocation;

    private bool bossHasSpawned = false;
    private bool systemReady = false;

    void Start()
    {
        // Tunggu 1 detik saat game mulai untuk memastikan semua musuh ter-load
        StartCoroutine(PrepareSystem());
    }

    IEnumerator PrepareSystem()
    {
        yield return new WaitForSeconds(1.0f);
        systemReady = true;
        Debug.Log("Sistem BossManager siap memantau musuh.");
    }

    void Update()
    {
        // Jangan cek apa pun jika sistem belum siap atau bos sudah muncul
        if (!systemReady || bossHasSpawned) return;

        // Mencari musuh di scene
        enemy1[] remainingEnemies = Object.FindObjectsByType<enemy1>(FindObjectsSortMode.None);

        // Jika sistem sudah siap dan musuh benar-benar sudah 0
        if (remainingEnemies.Length == 0)
        {
            SpawnTheBoss();
        }
    }

    void SpawnTheBoss()
    {
        bossHasSpawned = true;
        if (bossPrefab != null && spawnLocation != null)
        {
            Instantiate(bossPrefab, spawnLocation.position, spawnLocation.rotation);
            Debug.Log("Semua musuh habis! Bos muncul.");
        }
    }
}