using UnityEngine;

public class EnemyProjectile : MonoBehaviour
{
    [Header("Projectile")]
    [SerializeField] private float speed = 6f;
    [SerializeField] private int damage = 1;
    [SerializeField] private float lifetime = 4f;

    [Header("Audio")]
    [SerializeField] private AudioClip impactClip;
    [SerializeField] private float impactVolume = 1f;

    private Rigidbody2D rb;

    private void Awake()
    {
        // Gets the Rigidbody used to move the projectile.
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        // Removes the projectile after a few seconds.
        Destroy(gameObject, lifetime);
    }

    public void Initialize(Vector2 direction)
    {
        // Sends the projectile in the selected direction.
        rb.linearVelocity = direction.normalized * speed;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Checks if the projectile touched the player.
        PlayerHealth playerHealth =
            other.GetComponentInParent<PlayerHealth>();

        if (playerHealth == null)
        {
            return;
        }

        // Applies damage to the player.
        playerHealth.TakeDamage(damage);

        // Plays the impact sound at the collision position.
        if (impactClip != null)
        {
            AudioSource.PlayClipAtPoint(
                impactClip,
                transform.position,
                impactVolume
            );
        }

        // Removes the projectile after hitting the player.
        Destroy(gameObject);
    }
}