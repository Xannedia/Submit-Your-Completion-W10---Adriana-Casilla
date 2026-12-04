using UnityEngine;

public class bullet : MonoBehaviour
{
    public float speed = 10f;
    public int damage = 10;
    public bool firedByPlayer;

    private Rigidbody2D rb;
    private bool hasHit = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void SetDirection(Vector2 newDirection)
    {
        // Grab Rigidbody2D directly if SetDirection is called before Awake()
        if (rb == null)
            rb = GetComponent<Rigidbody2D>();

        if (rb == null)
        {
            Debug.LogError("Bullet is missing its Rigidbody2D!");
            return;
        }

        // Fallback in case Speed was set to 0 in the Inspector
        if (speed <= 0f)
            speed = 10f;

        gameObject.SetActive(true);
        rb.linearVelocity = newDirection.normalized * speed;
    }

       private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasHit) return;

        // Ignore the shooter (Player ignores Player bullets; Enemies ignore Enemy bullets)
        if (firedByPlayer && other.CompareTag("Player")) return;
        if (!firedByPlayer && other.CompareTag("Enemy")) return;

        if (other.CompareTag("Wall"))
        {
            hasHit = true;
            Destroy(gameObject);
        }
        else if (firedByPlayer && other.CompareTag("Enemy"))
        {
            EnemyHealth enemyHealth = other.GetComponentInParent<EnemyHealth>();

            if (enemyHealth != null)
            {
                hasHit = true;
                enemyHealth.TakeDamage(damage);
                Destroy(gameObject);
            }
        }
        else if (!firedByPlayer && other.CompareTag("Player"))
        {
            PlayerHealth playerHealth = other.GetComponentInParent<PlayerHealth>();

            if (playerHealth != null)
            {
                hasHit = true;
                playerHealth.TakeDamage(damage);
                Destroy(gameObject);
            }
        }
    }
}

