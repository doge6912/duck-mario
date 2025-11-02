using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class DuckMovement : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 8f;
    public float sprintMultiplier = 1.6f;
    private float baseSpeed;

    [Header("Jump")]
    public float jumpVelocity = 14f;
    public float coyoteTime = 0.12f;
    public float jumpBuffer = 0.12f;
    private float lastGrounded, lastJumpPress;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundRadius = 0.15f;
    public LayerMask groundMask;

    [Header("Visuals")]
    public SpriteRenderer sr;
    private bool facingRight = true;

    [Header("Health")]
    public int maxHealth = 100;
    private int health;
    private bool invincible;
    public float invincibilityTime = 1.5f;

    private Rigidbody2D rb;
    private DuckGameManager gm;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        gm = FindObjectOfType<DuckGameManager>();
        baseSpeed = moveSpeed;
        health = maxHealth;
        if (!groundCheck) groundCheck = transform;
        if (!sr) sr = GetComponentInChildren<SpriteRenderer>();
    }

    private void Update()
    {
        float h = Input.GetAxisRaw("Horizontal");
        if (h > 0 && !facingRight) Flip();
        if (h < 0 && facingRight) Flip();

        if (Input.GetButtonDown("Jump")) lastJumpPress = Time.time;

        bool sprint = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
        moveSpeed = sprint ? baseSpeed * sprintMultiplier : baseSpeed;

        rb.velocity = new Vector2(h * moveSpeed, rb.velocity.y);
    }

    private void FixedUpdate()
    {
        bool grounded = Physics2D.OverlapCircle(groundCheck.position, groundRadius, groundMask);
        if (grounded) lastGrounded = Time.time;

        bool canJump = grounded || (Time.time - lastGrounded <= coyoteTime);
        if (canJump && Time.time - lastJumpPress <= jumpBuffer)
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpVelocity);
            lastJumpPress = -10f;
        }
    }

    public void TakeDamage(int dmg)
    {
        if (invincible || health <= 0) return;
        health -= dmg;
        gm.UpdateHealthUI(health);
        if (health <= 0) Die();
        else StartCoroutine(Invincibility());
    }

    public void Heal(int amt)
    {
        health = Mathf.Min(maxHealth, health + amt);
        gm.UpdateHealthUI(health);
    }

    public void ApplySlow(float factor, float duration)
    {
        StartCoroutine(SlowRoutine(factor, duration));
    }

    private IEnumerator SlowRoutine(float factor, float dur)
    {
        float old = baseSpeed;
        baseSpeed *= factor;
        yield return new WaitForSeconds(dur);
        baseSpeed = old;
    }

    private IEnumerator Invincibility()
    {
        invincible = true;
        float t = 0;
        while (t < invincibilityTime)
        {
            sr.color = t % 0.2f < 0.1f ? Color.white : new Color(1, 1, 1, 0.5f);
            t += Time.deltaTime;
            yield return null;
        }
        sr.color = Color.white;
        invincible = false;
    }

    private void Die()
    {
        gm.LoseLife();
        transform.position = gm.spawnPoint.position;
        health = maxHealth;
        gm.UpdateHealthUI(health);
    }

    private void Flip()
    {
        facingRight = !facingRight;
        Vector3 s = transform.localScale;
        s.x *= -1;
        transform.localScale = s;
    }

    public bool IsFacingRight() => facingRight;

    private void OnDrawGizmosSelected()
    {
        if (groundCheck) Gizmos.DrawWireSphere(groundCheck.position, groundRadius);
    }
}