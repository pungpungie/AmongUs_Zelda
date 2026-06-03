using UnityEngine;
using System.Collections;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;

    private Rigidbody2D rb;
    private Vector2 movement;
    private SpriteRenderer spriteRenderer;

    [Header("Invincibility")]
    public float invincibilityTime = 1.5f;
    private bool isInvincible = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb == null)
            rb = gameObject.AddComponent<Rigidbody2D>();

        rb.gravityScale = 0;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;

        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");

        movement = new Vector2(moveX, moveY).normalized;

        if (spriteRenderer != null && moveX != 0)
            spriteRenderer.flipX = moveX < 0;
    }

    void FixedUpdate()
    {
        Vector2 newPosition = rb.position + movement * moveSpeed * Time.fixedDeltaTime;
        rb.MovePosition(newPosition);
    }

    // UBAH INI: Dari OnCollisionEnter2D jadi OnTriggerEnter2D
    void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Kena trigger dengan: " + other.gameObject.name);
        Debug.Log("Tag: " + other.gameObject.tag);

        if (other.CompareTag("Enemy") && !isInvincible)
        {
            Debug.Log(">>> KENA ENEMY! <<<");
            GameManager.Instance.TakeDamage(1);
            StartCoroutine(InvincibilityFrames());
        }

        if (other.CompareTag("Finish"))
        {
            GameManager.Instance.ReachFinish();
        }
    }

    IEnumerator InvincibilityFrames()
    {
        isInvincible = true;
        float elapsed = 0;

        while (elapsed < invincibilityTime)
        {
            spriteRenderer.enabled = !spriteRenderer.enabled;
            yield return new WaitForSeconds(0.1f);
            elapsed += 0.1f;
        }

        spriteRenderer.enabled = true;
        isInvincible = false;
    }

    public void StartBlinking()
    {
        if (!isInvincible)
            StartCoroutine(InvincibilityFrames());
    }
}