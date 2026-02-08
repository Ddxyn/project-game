using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections; // Dibutuhkan untuk IEnumerator

public class PindahScene : MonoBehaviour
{
    public string namaSceneTujuan = "stage 1";
    public Animator fadeAnimator; // Tarik objek FadeImage ke sini

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            StartCoroutine(ProsesPindah());
        }
    }

    IEnumerator ProsesPindah()
    {
        // Jalankan animasi FadeOut
        fadeAnimator.SetTrigger("StartFadeOut");

        // Tunggu selama 1 detik (sesuaikan dengan durasi animasi)
        yield return new WaitForSeconds(1f);

        // Baru pindah scene
        SceneManager.LoadScene(namaSceneTujuan);
    }
}