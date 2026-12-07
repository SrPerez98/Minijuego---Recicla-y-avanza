using UnityEngine;

public class RangedEnemy : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float preferredDistance = 5f;
    [SerializeField] private float distanceTolerance = 0.5f;

    [Header("Attack")]
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float attackCooldown = 2f;

    private Transform player;
    private Rigidbody2D rb;

    private GameFeedbackManager feedbackManager;

    private float attackCooldownRemaining = 0f;

    private void Awake()
    {
        // Gets the Rigidbody used for enemy movement.
        rb =
            GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        // Finds the player using the Player tag.
        GameObject playerObject =
            GameObject.FindGameObjectWithTag(
                "Player"
            );

        if (playerObject != null)
        {
            player =
                playerObject.transform;
        }

        // Finds the manager used for attack feedback.
        feedbackManager =
            FindAnyObjectByType<
                GameFeedbackManager
            >();
    }

    private void Update()
    {
        // Updates the attack timer and checks if the enemy can shoot.
        UpdateAttackCooldown();
        TryShoot();
    }

    private void FixedUpdate()
    {
        // Controls the movement toward or away from the player.
        HandleMovement();
    }

    private void HandleMovement()
    {
        // Stops the enemy if the player cannot be found.
        if (player == null)
        {
            rb.linearVelocity =
                Vector2.zero;

            return;
        }

        // Calculates the direction and distance to the player.
        Vector2 direction =
            (
                (Vector2)player.position -
                rb.position
            ).normalized;

        float distance =
            Vector2.Distance(
                rb.position,
                player.position
            );

        // Moves closer if the player is too far away.
        if (
            distance >
            preferredDistance +
            distanceTolerance
        )
        {
            rb.linearVelocity =
                direction *
                moveSpeed;
        }
        // Moves away if the player is too close.
        else if (
            distance <
            preferredDistance -
            distanceTolerance
        )
        {
            rb.linearVelocity =
                -direction *
                moveSpeed;
        }
        else
        {
            // Stops when the enemy is at the preferred distance.
            rb.linearVelocity =
                Vector2.zero;
        }
    }

    private void TryShoot()
    {
        // Stops if the required references are missing.
        if (
            player == null ||
            projectilePrefab == null ||
            firePoint == null
        )
        {
            return;
        }

        // Waits until the attack cooldown is finished.
        if (
            attackCooldownRemaining >
            0f
        )
        {
            return;
        }

        Shoot();

        // Restarts the attack cooldown.
        attackCooldownRemaining =
            attackCooldown;
    }

    private void Shoot()
    {
        // Calculates the direction from the fire point to the player.
        Vector2 direction =
            (
                (Vector2)player.position -
                (Vector2)firePoint.position
            ).normalized;

        // Creates the projectile at the fire point.
        GameObject projectileObject =
            Instantiate(
                projectilePrefab,
                firePoint.position,
                Quaternion.identity
            );

        // Sends the shooting direction to the projectile.
        EnemyProjectile projectile =
            projectileObject
                .GetComponent<
                    EnemyProjectile
                >();

        if (projectile != null)
        {
            projectile.Initialize(
                direction
            );
        }

        // Plays the shooting feedback effect.
        if (feedbackManager != null)
        {
            feedbackManager
                .PlayEnemyShootFeedback();
        }
    }

    private void UpdateAttackCooldown()
    {
        // Reduces the remaining time before the next shot.
        if (
            attackCooldownRemaining >
            0f
        )
        {
            attackCooldownRemaining -=
                Time.deltaTime;
        }
    }
}