using System.Collections;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] private int maxHealth = 3;

    [Header("Visual")]
    [SerializeField] private Animator enemyAnimator;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip deathClip;

    [Header("Death")]
    [SerializeField] private float deathAnimationDuration = 0.6f;

    private int currentHealth;
    private bool isDead = false;

    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;
    public bool IsDead => isDead;

    private void Awake()
    {
        // Sets the enemy health to its maximum value.
        currentHealth = maxHealth;

        // Finds the Animator if it was not assigned manually.
        if (enemyAnimator == null)
        {
            enemyAnimator = GetComponentInChildren<Animator>();
        }

        // Finds the AudioSource attached to the enemy.
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }
    }

    public void TakeDamage(int damage)
    {
        // Prevents damage after the enemy has died.
        if (isDead)
        {
            return;
        }

        // Reduces health and prevents negative values.
        currentHealth -= damage;
        currentHealth = Mathf.Max(currentHealth, 0);

        // Starts the death sequence when health reaches zero.
        if (currentHealth <= 0)
        {
            StartCoroutine(Die());
            return;
        }

        // Plays the hurt animation if the enemy survives.
        if (enemyAnimator != null)
        {
            enemyAnimator.SetTrigger("Hurt");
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

        // Disables melee enemy behavior after death.
        MeleeEnemy meleeEnemy = GetComponent<MeleeEnemy>();

        if (meleeEnemy != null)
        {
            meleeEnemy.enabled = false;
        }

        // Disables ranged enemy behavior after death.
        RangedEnemy rangedEnemy = GetComponent<RangedEnemy>();

        if (rangedEnemy != null)
        {
            rangedEnemy.enabled = false;
        }

        // Stops the enemy movement.
        Rigidbody2D rb = GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
        }

        // Stops active animations and plays the death animation.
        if (enemyAnimator != null)
        {
            enemyAnimator.ResetTrigger("Attack");
            enemyAnimator.ResetTrigger("Hurt");
            enemyAnimator.SetBool("IsMoving", false);
            enemyAnimator.SetTrigger("Death");
        }

        // Plays the enemy death sound.
        if (audioSource != null && deathClip != null)
        {
            audioSource.PlayOneShot(deathClip);
        }

        // Waits for the animation before removing the enemy.
        yield return new WaitForSeconds(deathAnimationDuration);

        Destroy(gameObject);
    }
}