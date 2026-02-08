using UnityEngine;

public class BossAttack : MonoBehaviour
{
    public int damage = 2;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            player p = other.GetComponent<player>();
            if (p != null && !p.isDead)
            {
                p.TakeDamage(1);
            }
        }
    }
}