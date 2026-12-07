using System.Collections;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] private int maxHealth = 5;

    [Header("Visual")]
    [SerializeField] private Animator playerAnimator;
    [SerializeField] private SpriteRenderer playerSpriteRenderer;
    [SerializeField] private float damageFlashDuration = 0.15f;

    [Header("Death")]
    [SerializeField] private float deathAnimationDuration = 0.7f;

    private int currentHealth;
    private bool isDead = false;

    private PlayerController playerController;
    private Rigidbody2D rb;
    private GameManager gameManager;
    private GameFeedbackManager feedbackManager;

    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;
    public bool IsDead => isDead;

    private void Awake()
    {
        // Sets the starting health to the maximum value.
        currentHealth = maxHealth;

        // Gets the main components used by the player.
        playerController = GetComponent<PlayerController>();
        rb = GetComponent<Rigidbody2D>();

        // Finds the Animator if it was not assigned manually.
        if (playerAnimator == null)
        {
            playerAnimator = GetComponentInChildren<Animator>();
        }

        // Finds the SpriteRenderer used for damage feedback.
        if (playerSpriteRenderer == null)
        {
            playerSpriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }
    }

    private void Start()
    {
        // Finds the managers used for game over and feedback effects.
        gameManager = FindAnyObjectByType<GameManager>();
        feedbackManager = FindAnyObjectByType<GameFeedbackManager>();
    }

    public void TakeDamage(int damage)
    {
        // Prevents damage after the player has already died.
        if (isDead)
        {
            return;
        }

        // Reduces health and prevents negative values.
        currentHealth -= damage;
        currentHealth = Mathf.Max(currentHealth, 0);

        // Plays the damage feedback effect.
        if (feedbackManager != null)
        {
            feedbackManager.PlayPlayerDamageFeedback();
        }

        // Makes the player flash when damage is received.
        if (playerSpriteRenderer != null)
        {
            StartCoroutine(DamageFlash());
        }

        // Starts the death sequence when health reaches zero.
        if (currentHealth <= 0)
        {
            StartCoroutine(Die());
        }
    }

    private IEnumerator DamageFlash()
    {
        // Saves the original sprite color.
        Color originalColor = playerSpriteRenderer.color;

        // Changes the player color briefly to show damage.
        playerSpriteRenderer.color = Color.red;

        yield return new WaitForSeconds(damageFlashDuration);

        // Restores the original color if the player is still alive.
        if (!isDead)
        {
            playerSpriteRenderer.color = originalColor;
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

        // Disables player movement after death.
        if (playerController != null)
        {
            playerController.enabled = false;
        }

        // Disables automatic melee attacks after death.
        PlayerMeleeAttack meleeAttack = GetComponent<PlayerMeleeAttack>();

        if (meleeAttack != null)
        {
            meleeAttack.enabled = false;
        }

        // Stops the player movement immediately.
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
        }

        // Stops active animations and plays the death animation.
        if (playerAnimator != null)
        {
            playerAnimator.ResetTrigger("Attack");
            playerAnimator.ResetTrigger("Dash");
            playerAnimator.SetBool("IsMoving", false);
            playerAnimator.SetTrigger("Death");
        }

        // Plays the death feedback effect.
        if (feedbackManager != null)
        {
            feedbackManager.PlayPlayerDeathFeedback(transform.position);
        }

        // Waits for the death animation before showing Game Over.
        yield return new WaitForSeconds(deathAnimationDuration);

        if (gameManager != null)
        {
            gameManager.GameOver();
        }
    }
}