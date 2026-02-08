using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Video;
using System.Collections;

public class player : MonoBehaviour
{
    [Header("Atribut & Kesehatan")]
    public int health = 10;
    public int baseDamage = 1;
    public bool isDead = false;
    public float invincibilityDuration = 1.5f;

    [Header("Setelan Gerak")]
    public float speed = 8f;
    public float jumpForce = 12f;
    public float knockbackForce = 7f;

    [Header("Sistem Serang")]
    public Transform attackPoint;
    public float attackRange = 0.5f;
    public LayerMask enemyLayers;

    [Header("UI & Video Tamat")]
    public GameObject gameOverUI;
    public GameObject videoObject;
    public float deathAnimDelay = 2.0f; // Berapa lama animasi mati sebelum video
    public float deathFlyForce = 3f;    // Pentalan kecil ke atas saat mati

    private Rigidbody2D rb;
    private Animator anim;
    private SpriteRenderer sr;
    private VideoPlayer vPlayer;

    private float moveX;
    private bool isGrounded;
    private bool isHurt = false;
    private bool isInvincible = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();

        if (videoObject != null)
        {
            vPlayer = videoObject.GetComponent<VideoPlayer>();
            vPlayer.audioOutputMode = VideoAudioOutputMode.None; // Audio Mati
            vPlayer.playOnAwake = false;
        }

        rb.freezeRotation = true;
        Time.timeScale = 1f;
    }

    void Update()
    {
        if (isDead) return; // Kunci total jika mati
        if (isHurt) return;

        moveX = 0;
        if (Keyboard.current.dKey.isPressed) moveX = 1;
        else if (Keyboard.current.aKey.isPressed) moveX = -1;

        if (Keyboard.current.wKey.wasPressedThisFrame && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            isGrounded = false;
        }

        if (Keyboard.current.pKey.wasPressedThisFrame) Attack();

        if (moveX > 0) transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, 1);
        else if (moveX < 0) transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, 1);

        HandleAnimation();
    }

    void FixedUpdate()
    {
        if (isDead || isHurt) return;
        rb.linearVelocity = new Vector2(moveX * speed, rb.linearVelocity.y);
    }

    void Attack()
    {
        anim.Play("serang");
        if (attackPoint == null) return;
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, enemyLayers);
        foreach (Collider2D enemy in hitEnemies)
        {
            enemy.SendMessage("TakeDamage", baseDamage, SendMessageOptions.DontRequireReceiver);
        }
    }

    public void TakeDamage(int amount)
    {
        if (isDead || isInvincible) return;

        health -= amount;
        Debug.Log("Darah mc: " + health);

        if (health <= 0)
        {
            health = 0;
            StartCoroutine(ForceDieSequence());
        }
        else
        {
            StartCoroutine(BecomeInvincible());
            StartCoroutine(PlayerKnockback());
        }
    }

    IEnumerator BecomeInvincible()
    {
        isInvincible = true;
        float timer = 0;
        while (timer < invincibilityDuration)
        {
            sr.enabled = !sr.enabled;
            yield return new WaitForSeconds(0.1f);
            timer += 0.1f;
        }
        sr.enabled = true;
        isInvincible = false;
    }

    IEnumerator PlayerKnockback()
    {
        isHurt = true;
        float side = transform.localScale.x > 0 ? -1 : 1;
        rb.linearVelocity = Vector2.zero;
        rb.AddForce(new Vector2(side * knockbackForce, 3f), ForceMode2D.Impulse);
        yield return new WaitForSeconds(0.3f);
        isHurt = false;
    }

    // SEQUENCE MATI YANG TIDAK BISA DIHENTIKAN (ANTI-FREEZE)
    IEnumerator ForceDieSequence()
    {
        if (isDead) yield break;
        isDead = true;
        isInvincible = true;

        // 1. Matikan Kontrol & Collider Segera
        GetComponent<Collider2D>().enabled = false;
        this.enabled = false;

        // 2. Mainkan Animasi & Pentalan Kecil
        anim.Play("playermati", 0, 0f);
        rb.linearVelocity = Vector2.zero;
        rb.gravityScale = 0;
        rb.AddForce(Vector2.up * deathFlyForce, ForceMode2D.Impulse);

        // 3. Paksa berhenti melayang setelah 0.2 detik (Realtime)
        yield return new WaitForSecondsRealtime(0.2f);
        rb.linearVelocity = Vector2.zero;

        // 4. Tunggu animasi mati selesai (Realtime mencegah freeze)
        yield return new WaitForSecondsRealtime(deathAnimDelay);

        // 5. Jalankan Video Tamat
        if (videoObject != null && vPlayer != null)
        {
            videoObject.SetActive(true);
            vPlayer.Play();
            vPlayer.loopPointReached += OnVideoEnd;
        }
        else
        {
            if (gameOverUI != null) gameOverUI.SetActive(true);
        }
    }

    void OnVideoEnd(VideoPlayer vp)
    {
        if (gameOverUI != null) gameOverUI.SetActive(true);
        Time.timeScale = 0f; // Game berhenti total setelah video
    }

    void HandleAnimation()
    {
        if (isDead || isHurt) return;
        if (anim.GetCurrentAnimatorStateInfo(0).IsName("serang") && anim.GetCurrentAnimatorStateInfo(0).normalizedTime < 1.0f) return;

        if (!isGrounded) anim.Play("lompat");
        else if (moveX != 0) anim.Play("lari");
        else anim.Play("tegak");
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground")) isGrounded = true;
    }

    void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }
}