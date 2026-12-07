using System.Collections;
using UnityEngine;

public class BossController : MonoBehaviour
{
    [Header("Boss Health")]
    [SerializeField] private float maxHealth = 100f;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 2f;

    [Header("Damage")]
    [SerializeField] private int contactDamage = 1;
    [SerializeField] private float attackCooldown = 1f;

    [Header("Visual")]
    [SerializeField] private Animator bossAnimator;
    [SerializeField] private bool useAttackAnimation = false;

    [Header("Death")]
    [SerializeField] private float deathAnimationDuration = 0.7f;

    private float currentHealth;
    private float attackCooldownTimer = 0f;

    private Transform player;
    private Rigidbody2D rb;
    private Collider2D bossCollider;
    private BossManager bossManager;

    private bool isDead = false;

    private void Awake()
    {
        // Gets the main components used by the boss.
        rb = GetComponent<Rigidbody2D>();
        bossCollider = GetComponent<Collider2D>();

        currentHealth = maxHealth;

        // Finds the Animator if it was not assigned manually.
        if (bossAnimator == null)
        {
            bossAnimator = GetComponentInChildren<Animator>();
        }
    }

    private void Start()
    {
        // Finds the player in the current scene.
        PlayerController playerController =
            FindAnyObjectByType<PlayerController>();

        if (playerController != null)
        {
            player = playerController.transform;
        }

        // Finds the manager that controls the boss fight.
        bossManager =
            FindAnyObjectByType<BossManager>();
    }

    private void Update()
    {
        // Reduces the attack cooldown timer.
        if (attackCooldownTimer > 0f)
        {
            attackCooldownTimer -= Time.deltaTime;
        }
    }

    private void FixedUpdate()
    {
        // Stops movement after the boss is defeated.
        if (isDead)
        {
            return;
        }

        MoveTowardsPlayer();
    }

    private void MoveTowardsPlayer()
    {
        if (player == null)
        {
            return;
        }

        // Calculates the direction from the boss to the player.
        Vector2 direction =
            ((Vector2)player.position - rb.position).normalized;

        rb.linearVelocity =
            direction * moveSpeed;
    }

    public void TakeDamage(float damage)
    {
        // Prevents damage after the boss is defeated.
        if (isDead)
        {
            return;
        }

        currentHealth -= damage;

        Debug.Log(
            "Boss health: " +
            currentHealth +
            " / " +
            maxHealth
        );

        // Starts the death sequence when health reaches zero.
        if (currentHealth <= 0f)
        {
            StartCoroutine(Die());
        }
    }

    private IEnumerator Die()
    {
        // Prevents the death sequence from running more than once.
        if (isDead)
        {
            yield break;
        }

        isDead = true;

        // Stops the boss movement.
        rb.linearVelocity = Vector2.zero;

        // Disables collisions after the boss is defeated.
        if (bossCollider != null)
        {
            bossCollider.enabled = false;
        }

        // Plays the death animation.
        if (bossAnimator != null)
        {
            bossAnimator.SetTrigger("Death");
        }

        // Waits for the animation to finish.
        yield return new WaitForSeconds(
            deathAnimationDuration
        );

        // Notifies the manager that the boss was defeated.
        if (bossManager != null)
        {
            bossManager.BossDefeated();
        }

        Destroy(gameObject);
    }

    private void OnCollisionStay2D(
        Collision2D collision
    )
    {
        // Prevents attacks after the boss is defeated.
        if (isDead)
        {
            return;
        }

        // Waits until the attack cooldown is finished.
        if (attackCooldownTimer > 0f)
        {
            return;
        }

        if (!collision.gameObject.CompareTag("Player"))
        {
            return;
        }

        PlayerHealth playerHealth =
            collision.gameObject.GetComponent<PlayerHealth>();

        if (playerHealth == null)
        {
            return;
        }

        // Plays the attack animation if this boss has one.
        if (
            useAttackAnimation &&
            bossAnimator != null
        )
        {
            bossAnimator.SetTrigger("Attack");
        }

        // Applies contact damage to the player.
        playerHealth.TakeDamage(contactDamage);

        // Restarts the attack cooldown.
        attackCooldownTimer = attackCooldown;
    }
}