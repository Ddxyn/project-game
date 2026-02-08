using UnityEngine;
using UnityEngine.SceneManagement;

public class HealthSystem : MonoBehaviour
{
    public GameObject gameOverUI; // Taruh GameOverPanel di sini
    private bool isDead = false;

    // Fungsi ini dipanggil saat Player terkena serangan musuh
    public void TakeDamage()
    {
        if (isDead) return;

        // Di sini kamu bisa tambahkan pengurangan darah
        // Untuk contoh ini, kita anggap sekali kena langsung mati
        Die();
    }

    void Die()
    {
        isDead = true;
        Debug.Log("Player Mati!");

        // Memunculkan UI Game Over
        if (gameOverUI != null)
        {
            gameOverUI.SetActive(true);
        }

        // Menghentikan waktu game (opsional)
        Time.timeScale = 0f;
    }

    // Fungsi untuk tombol Retry
    public void RestartGame()
    {
        Time.timeScale = 1f; // Mengembalikan waktu normal
        // Mengulang ke Stage 1
        SceneManager.LoadScene("stage 1");
    }
}