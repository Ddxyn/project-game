using UnityEngine;
using UnityEngine.UI; // Penting untuk UI!

public class hp : MonoBehaviour
{
    public player playerScript;
    public GameObject[] hearts;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (playerScript == null) return;

        for (int i = 0; i < hearts.Length; i++)
        {
            // PENGAMAN: Cek apakah objek hearts[i] ada isinya sebelum di SetActive
            if (hearts[i] != null)
            {
                if (i < playerScript.health)
                {
                    hearts[i].SetActive(true);
                }
                else
                {
                    hearts[i].SetActive(false);
                }
            }
            else
            {
                Debug.LogWarning("Ada slot hearts yang belum diisi di Inspector!");
            }
        }
    }
}
