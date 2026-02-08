using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [Header("Referensi Objek")]
    public VideoPlayer videoPlayer;
    public GameObject videoUI;

    [Header("Pengaturan Scene")]
    // Sekarang kamu bisa mengisi nama scene di Inspector Unity
    public string namaSceneTujuan = "Stage 1";

    void Start()
    {
        // Berlangganan ke event ketika video selesai diputar
        if (videoPlayer != null)
        {
            videoPlayer.loopPointReached += SelesaiNontonVideo;
        }
    }

    public void StartGame()
    {
        if (videoUI != null && videoPlayer != null)
        {
            videoUI.SetActive(true); // Munculkan layar video
            videoPlayer.Play(); // Mulai putar video
        }
    }

    // Fungsi ini akan otomatis terpanggil saat video habis
    void SelesaiNontonVideo(VideoPlayer vp)
    {
        Debug.Log("Video Selesai, Pindah ke: " + namaSceneTujuan);

        // Memuat scene berdasarkan nama yang kamu tulis di Inspector
        SceneManager.LoadScene(namaSceneTujuan);
    }
}