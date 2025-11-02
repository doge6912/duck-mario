using UnityEngine;
using System.Collections;

public class Enemy : MonoBehaviour
{
    public enum Type { Fly, Bee, Fox }
    [Header("Enemy Type")]
    public Type enemyType = Type.Fox;

    [Header("Stats")]
    public int damage = 10;
    public int scoreValue = 100;
    public int health = 1;

    [Header("Movement")]
    public float moveSpeed = 2f;
    public float patrolDistance = 3f;
    public float detectionRange = 6f;
    public float chargeSpeed = 8f;
    public float slowDuration = 2f;

    private Vector3 startPos;
    private Transform player;
    private Rigidbody2D rb;
    private DuckGameManager gm;
    private bool isDead;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        gm = FindObjectOfType<DuckGameManager>();
        startPos = transform.position;
    }

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player")?.transform;
    }

    private void Update()
    {
        if (isDead || !player) return;

        switch (enemyType)
        {
            case Type.Fly: FlyPatrol(); break;
            case Type.Bee: BeePatrol(); break;
            case Type.Fox: FoxPatrol(); break;
        }
    }

    void FlyPatrol()
    {
        float t = Time.time * moveSpeed;
        Vector3 offset = new Vector3(Mathf.Sin(t) * patrolDistance, Mathf.Cos(t * 1.5f) * 1.5f, 0);
        transform.position = startPos + offset;
    }

    void BeePatrol()
    {
        float dist = Vector2.Distance(transform.position, player.position);
        if (dist < detectionRange && !isDead)
            StartCoroutine(BeeAttack());
        else
            FoxPatrol();
    }

    IEnumerator BeeAttack()
    {
        Vector3 dir = (player.position - transform.position).normalized;
        float timer = 0f;
        while (timer < 0.6f)
        {
            transform.position += dir * chargeSpeed * Time.deltaTime;
            timer += Time.deltaTime;
            yield return null;
        }
        player.GetComponent<DuckMovement>()?.ApplySlow(0.5f, slowDuration);
    }

    void FoxPatrol()
    {
        float x = Mathf.PingPong(Time.time * moveSpeed, patrolDistance * 2) - patrolDistance;
        transform.position = startPos + Vector3.right * x;
    }

    private void OnCollisionEnter2D(Collision2D col)
    {
        if (isDead || !col.gameObject.CompareTag("Player")) return;

        bool fromAbove = col.contacts[0].normal.y < -0.7f;
        if (fromAbove)
        {
            TakeDamage(1);
            Rigidbody2D prb = col.gameObject.GetComponent<Rigidbody2D>();
            prb.velocity = new Vector2(prb.velocity.x, 12f);
        }
        else
        {
            gm.TakeDamage(damage);
        }
    }

    public void TakeDamage(int dmg)
    {
        health -= dmg;
        if (health <= 0) Die();
        else StartCoroutine(Flash());
    }

    void Die()
    {
        if (isDead) return;
        isDead = true;
        gm.AddScore(scoreValue);
        GetComponent<Collider2D>().enabled = false;
        StartCoroutine(ScaleDown());
    }

    IEnumerator Flash()
    {
        var sr = GetComponent<SpriteRenderer>();
        Color c = sr.color;
        sr.color = Color.red;
        yield return new WaitForSeconds(0.1f);
        sr.color = c;
    }

    IEnumerator ScaleDown()
    {
        Vector3 start = transform.localScale;
        float t = 0;
        while (t < 0.3f)
        {
            transform.localScale = Vector3.Lerp(start, Vector3.zero, t / 0.3f);
            t += Time.deltaTime;
            yield return null;
        }
        Destroy(gameObject);
    }
}