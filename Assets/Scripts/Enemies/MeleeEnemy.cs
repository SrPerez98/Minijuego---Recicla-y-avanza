using UnityEngine;

public class MeleeEnemy : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 2.5f;

    [Header("Attack")]
    [SerializeField] private int damage = 1;
    [SerializeField] private float attackCooldown = 1f;

    [Header("Visual")]
    [SerializeField] private Animator enemyAnimator;
    [SerializeField] private SpriteRenderer enemySpriteRenderer;

    private Transform player;
    private Rigidbody2D rb;

    private float attackCooldownTimer = 0f;

    private void Awake()
    {
        // Gets the Rigidbody used for enemy movement.
        rb = GetComponent<Rigidbody2D>();

        // Finds the Animator if it was not assigned manually.
        if (enemyAnimator == null)
        {
            enemyAnimator = GetComponentInChildren<Animator>();
        }

        // Finds the SpriteRenderer used to flip the enemy sprite.
        if (enemySpriteRenderer == null)
        {
            enemySpriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }
    }

    private void Start()
    {
        // Finds the player using the Player tag.
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            player = playerObject.transform;
        }
    }

    private void Update()
    {
        // Reduces the attack cooldown timer.
        if (attackCooldownTimer > 0f)
        {
            attackCooldownTimer -= Time.deltaTime;
        }

        UpdateAnimation();
    }

    private void FixedUpdate()
    {
        // Stops the enemy if the player cannot be found.
        if (player == null)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        // Calculates the direction from the enemy to the player.
        Vector2 direction =
            (player.position - transform.position).normalized;

        // Moves the enemy toward the player.
        rb.linearVelocity = direction * moveSpeed;

        UpdateFacingDirection(direction);
    }

    private void UpdateAnimation()
    {
        if (enemyAnimator == null)
        {
            return;
        }

        // Checks if the enemy is currently moving.
        bool isMoving =
            rb != null &&
            rb.linearVelocity.sqrMagnitude > 0.01f;

        enemyAnimator.SetBool("IsMoving", isMoving);
    }

    private void UpdateFacingDirection(Vector2 direction)
    {
        if (enemySpriteRenderer == null)
        {
            return;
        }

        // Flips the sprite depending on the movement direction.
        if (direction.x > 0.01f)
        {
            enemySpriteRenderer.flipX = false;
        }
        else if (direction.x < -0.01f)
        {
            enemySpriteRenderer.flipX = true;
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        // Prevents the enemy from attacking before the cooldown ends.
        if (attackCooldownTimer > 0f)
        {
            return;
        }

        // Checks if the object in contact is the player.
        PlayerHealth playerHealth =
            collision.gameObject.GetComponentInParent<PlayerHealth>();

        if (playerHealth == null)
        {
            return;
        }

        // Plays the attack animation.
        if (enemyAnimator != null)
        {
            enemyAnimator.SetTrigger("Attack");
        }

        // Applies damage to the player.
        playerHealth.TakeDamage(damage);

        // Restarts the attack cooldown.
        attackCooldownTimer = attackCooldown;
    }
}