using UnityEngine;
using System.Collections;

public class BossController : MonoBehaviour
{
    [Header("Statistik Bos")]
    public int health = 20;
    public int damage = 2; // Damage saat memukul
    public int contactDamage = 1; // Damage saat menyentuh badan
    public float speed = 3f;
    public float stopDuration = 2f;
    public float knockbackForce = 5f;
    public float attackRange = 1.6f;

    [Header("Referensi")]
    public GameObject attackAreaObject;
    private Transform player;
    private Rigidbody2D rb;
    private Animator anim;

    private bool isDead = false;
    private bool isHurt = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();

        GameObject pObj = GameObject.FindGameObjectWithTag("Player");
        if (pObj != null) player = pObj.transform;

        // Otomatis set layer ke Enemy agar bisa dipukul player
        gameObject.layer = LayerMask.NameToLayer("Enemy");

        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.gravityScale = 3f;
        rb.freezeRotation = true;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

        if (attackAreaObject != null) attackAreaObject.SetActive(false);

        StartCoroutine(BossRoutine());
    }

    IEnumerator BossRoutine()
    {
        rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        anim.Play("tegak");
        yield return new WaitForSeconds(stopDuration);

        while (!isDead)
        {
            if (isHurt || player == null) { yield return null; continue; }

            float distanceToPlayer = Vector2.Distance(transform.position, player.position);

            if (distanceToPlayer > attackRange)
            {
                anim.Play("lari");
                float dirX = (player.position.x > transform.position.x) ? 1 : -1;
                rb.linearVelocity = new Vector2(dirX * speed, rb.linearVelocity.y);
                transform.localScale = new Vector3(dirX * Mathf.Abs(transform.localScale.x), transform.localScale.y, 1);
            }
            else
            {
                rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
                anim.Play("serang");
                yield return new WaitForSeconds(1.2f);
                anim.Play("tegak");
                yield return new WaitForSeconds(stopDuration);
            }
            yield return null;
        }
    }

    // --- DAMAGE SAAT MENYENTUH BADAN (KONTAK FISIK) ---
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!isDead && collision.gameObject.CompareTag("Player"))
        {
            // Mengirim damage ke player saat badan bersentuhan
            collision.gameObject.SendMessage("TakeDamage", contactDamage, SendMessageOptions.DontRequireReceiver);
        }
    }

    // --- FUNGSI UNTUK ANIMATION EVENT (SERANGAN SENJATA) ---
    public void ActivateAttack()
    {
        if (attackAreaObject != null) attackAreaObject.SetActive(true);
    }

    public void DeactivateAttack()
    {
        if (attackAreaObject != null) attackAreaObject.SetActive(false);
    }

    // --- SISTEM TERIMA DAMAGE ---
    public void TakeDamage(int amount)
    {
        if (isDead) return;
        health -= amount;
        if (health <= 0) Die();
        else
        {
            StopCoroutine(nameof(HitResponse));
            StartCoroutine(nameof(HitResponse));
        }
    }

    IEnumerator HitResponse()
    {
        isHurt = true;
        anim.Play("tegak");
        if (player != null)
        {
            float pushDir = (player.position.x > transform.position.x) ? -1 : 1;
            rb.linearVelocity = Vector2.zero;
            rb.AddForce(new Vector2(pushDir * knockbackForce, 4f), ForceMode2D.Impulse);
        }
        yield return new WaitForSeconds(0.5f);
        isHurt = false;
    }

    void Die()
    {
        isDead = true;
        StopAllCoroutines();
        if (attackAreaObject != null) attackAreaObject.SetActive(false);
        anim.Play("mati");
        rb.linearVelocity = Vector2.zero;
        // Matikan collider agar player bisa lewat saat bos mati
        GetComponent<Collider2D>().enabled = false;
        StartCoroutine(DisablePhysics());
    }

    IEnumerator DisablePhysics()
    {
        yield return new WaitForSeconds(0.5f);
        rb.simulated = false;
    }
}