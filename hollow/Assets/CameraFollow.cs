using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target; // Tarik player ke sini
    public float smoothing = 5f;
    public Vector3 offset = new Vector3(0, 0, -10); // Jarak kamera dari player

    void FixedUpdate()
    {
        if (target != null)
        {
            // Tentukan posisi tujuan
            Vector3 targetPosition = target.position + offset;

            // Gerakkan kamera secara halus (Lerp)
            transform.position = Vector3.Lerp(transform.position, targetPosition, smoothing * Time.fixedDeltaTime);
        }
    }
}