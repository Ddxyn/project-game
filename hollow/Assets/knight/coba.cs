using UnityEngine;

public class coba : MonoBehaviour
{
    public float speed = 10f; // Saya naikkan jadi 10 agar terasa geraknya
    public float jumpForce = 12f;

    private Rigidbody2D rb;
    private Animator anim;
    private float moveX;
    private bool isGrounded;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        rb.freezeRotation = true;
    }

    void Update()
    {
        // Baca Input
        moveX = 0;
        if (Input.GetKey(KeyCode.D)) moveX = 1;
        else if (Input.GetKey(KeyCode.A)) moveX = -1;

        // Loncat
        if (Input.GetKeyDown(KeyCode.W) && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            isGrounded = false;
        }

        // Serang
        if (Input.GetKeyDown(KeyCode.P))
        {
            anim.Play("serang");
        }

        // Balik Badan (Flip)
        if (moveX > 0) transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, 1);
        else if (moveX < 0) transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, 1);

        HandleAnimation();
    }

    void FixedUpdate()
    {
        // Gerakan memakai velocity
        rb.linearVelocity = new Vector2(moveX * speed, rb.linearVelocity.y);
    }

    void HandleAnimation()
    {
        // Cegah animasi lari menimpa animasi serang yang sedang main
        if (anim.GetCurrentAnimatorStateInfo(0).IsName("serang") && anim.GetCurrentAnimatorStateInfo(0).normalizedTime < 1.0f)
            return;

        if (!isGrounded) anim.Play("lompat");
        else if (moveX != 0) anim.Play("lari");
        else anim.Play("tegak");
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // PASTIKAN LANTAI ADA TAG "Ground"
        if (collision.gameObject.CompareTag("Ground")) isGrounded = true;
    }
}