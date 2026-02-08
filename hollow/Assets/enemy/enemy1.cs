using UnityEngine;
using System.Collections;

public class enemy1 : MonoBehaviour
{
    [Header("Atribut Musuh")]
    public int health = 3;
    public int damage = 1;
    public float speed = 2f;
    public Vector3 offset;

    [Header("Efek Knockback & Stun")]
    public float knockbackForce = 5f;
    public float stunDuration = 0.5f;
    private bool isStunned = false;
    private bool isDead = false;

    [Header("Referensi")]
    public Transform target;
    private Rigidbody2D rb;
    private Animator anim;
    private Vector2 currentScale;

    void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) target = playerObj.transform;

        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        currentScale = transform.localScale;

        if (rb != null) rb.freezeRotation = true;
    }

    void FixedUpdate()
    {
        if (target == null || isStunned || isDead) return;

        Vector3 targetPos = new Vector3(target.position.x, transform.position.y, transform.position.z) + offset;
        transform.position = Vector3.MoveTowards(transform.position, targetPos, speed * Time.deltaTime);

        anim.Play("jalanenemy1");

        if (target.position.x < transform.position.x)
            transform.localScale = new Vector2(-Mathf.Abs(currentScale.x), currentScale.y);
        else
            transform.localScale = new Vector2(Mathf.Abs(currentScale.x), currentScale.y);
    }

    public void TakeDamage(int damageAmount)
    {
        if (isDead) return;
        health -= damageAmount;

        if (health <= 0)
        {
            StartCoroutine(KnockbackRoutine());
            StartCoroutine(DieRoutine());
        }
        else
        {
            StartCoroutine(KnockbackRoutine());
        }
    }

    IEnumerator KnockbackRoutine()
    {
        isStunned = true;
        anim.Play("stunenemy1");

        if (target != null && rb != null)
        {
            Vector2 direction = (transform.position - target.position).normalized;
            // Gunakan rb.linearVelocity untuk Unity 6, atau rb.velocity untuk versi lama
            rb.linearVelocity = Vector2.zero;
            rb.AddForce(direction * knockbackForce, ForceMode2D.Impulse);
        }

        yield return new WaitForSeconds(stunDuration);
        if (!isDead) isStunned = false;
    }

    IEnumerator DieRoutine()
    {
        isDead = true;
        yield return new WaitForSeconds(0.2f);
        rb.linearVelocity = Vector2.zero;
        rb.gravityScale = 0;
        rb.simulated = false;

        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;

        anim.Play("deadenemy1");
        yield return new WaitForSeconds(2.0f);
        Destroy(gameObject);
    }

    // --- BAGIAN GABUNGAN ENEMY DAMAGE ---
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!isDead && collision.gameObject.CompareTag("Player"))
        {
            // Mencari script player atau HealthSystem
            // Pastikan nama class script di Player kamu adalah 'player' atau 'HealthSystem'
            player playerScript = collision.gameObject.GetComponent<player>();
            HealthSystem healthScript = collision.gameObject.GetComponent<HealthSystem>();

            if (playerScript != null)
            {
                playerScript.TakeDamage(damage);
            }
            else if (healthScript != null)
            {
                healthScript.TakeDamage(); // Memanggil fungsi mati di HealthSystem
            }
        }
    }
}