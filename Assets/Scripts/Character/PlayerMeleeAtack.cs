using System.Collections;
using UnityEngine;

public class PlayerMeleeAttack : MonoBehaviour
{
    [Header("Attack Settings")]
    [SerializeField] private int attackDamage = 1;
    [SerializeField] private float attackRange = 1.5f;
    [SerializeField] private float attackCooldown = 0.8f;

    [Header("Visual References")]
    [SerializeField] private Animator playerAnimator;
    [SerializeField] private GameObject attackVisual;
    [SerializeField] private float attackVisualDistance = 0.8f;
    [SerializeField] private float attackVisualDuration = 0.12f;

    private float attackCooldownTimer = 0f;

    private void Awake()
    {
        // Finds the player Animator if it was not assigned manually.
        if (playerAnimator == null)
        {
            playerAnimator = GetComponentInChildren<Animator>();
        }

        // Hides the attack visual when the game starts.
        if (attackVisual != null)
        {
            attackVisual.SetActive(false);
        }
    }

    private void Update()
    {
        // Prevents attacks while the game is paused.
        if (Time.timeScale == 0f)
        {
            return;
        }

        // Waits until the attack cooldown finishes.
        if (attackCooldownTimer > 0f)
        {
            attackCooldownTimer -= Time.deltaTime;
            return;
        }

        // Searches for the closest enemy or boss.
        Collider2D closestTarget = FindClosestTarget();

        if (closestTarget != null)
        {
            AttackTarget(closestTarget);

            attackCooldownTimer =
                attackCooldown;
        }
    }

    private Collider2D FindClosestTarget()
    {
        // Detects all colliders inside the attack range.
        Collider2D[] colliders =
            Physics2D.OverlapCircleAll(
                transform.position,
                attackRange
            );

        Collider2D closestTarget = null;
        float closestDistance =
            Mathf.Infinity;

        foreach (Collider2D collider in colliders)
        {
            // Checks if the detected object is a normal enemy.
            EnemyHealth enemyHealth =
                collider.GetComponentInParent<EnemyHealth>();

            // Checks if the detected object is a boss.
            BossController bossController =
                collider.GetComponentInParent<BossController>();

            bool validEnemy =
                enemyHealth != null &&
                !enemyHealth.IsDead;

            bool validBoss =
                bossController != null;

            // Ignores objects that cannot be attacked.
            if (!validEnemy && !validBoss)
            {
                continue;
            }

            Transform targetTransform;

            if (validBoss)
            {
                targetTransform =
                    bossController.transform;
            }
            else
            {
                targetTransform =
                    enemyHealth.transform;
            }

            // Calculates the distance to each target.
            float distance =
                Vector2.Distance(
                    transform.position,
                    targetTransform.position
                );

            // Keeps the closest valid target.
            if (distance < closestDistance)
            {
                closestDistance =
                    distance;

                closestTarget =
                    collider;
            }
        }

        return closestTarget;
    }

    private void AttackTarget(
        Collider2D targetCollider
    )
    {
        if (targetCollider == null)
        {
            return;
        }

        EnemyHealth enemyHealth =
            targetCollider
                .GetComponentInParent<EnemyHealth>();

        BossController bossController =
            targetCollider
                .GetComponentInParent<BossController>();

        // Stops if the target is not an enemy or boss.
        if (
            enemyHealth == null &&
            bossController == null
        )
        {
            return;
        }

        // Prevents attacks against enemies that are already dead.
        if (
            enemyHealth != null &&
            enemyHealth.IsDead
        )
        {
            return;
        }

        // Plays the attack animation.
        if (playerAnimator != null)
        {
            playerAnimator.SetTrigger(
                "Attack"
            );
        }

        Vector3 targetPosition;

        // Applies damage to the boss.
        if (bossController != null)
        {
            bossController.TakeDamage(
                attackDamage
            );

            targetPosition =
                bossController
                    .transform.position;

            Debug.Log(
                "Player attacked boss."
            );
        }
        else
        {
            // Applies damage to a normal enemy.
            enemyHealth.TakeDamage(
                attackDamage
            );

            targetPosition =
                enemyHealth
                    .transform.position;

            Debug.Log(
                "Player attacked enemy."
            );
        }

        // Shows the visual effect in the direction of the target.
        if (attackVisual != null)
        {
            StartCoroutine(
                ShowAttackVisual(
                    targetPosition
                )
            );
        }
    }

    private IEnumerator ShowAttackVisual(
        Vector3 targetPosition
    )
    {
        // Calculates the direction of the attack effect.
        Vector2 direction =
            (
                targetPosition -
                transform.position
            ).normalized;

        attackVisual
            .transform
            .localPosition =
                direction *
                attackVisualDistance;

        attackVisual.SetActive(true);

        yield return new WaitForSeconds(
            attackVisualDuration
        );

        // Hides the effect after a short time.
        attackVisual.SetActive(false);
    }

    public void IncreaseDamage(
        int amount
    )
    {
        // Increases the damage of the player's attack.
        attackDamage += amount;
    }

    public void IncreaseAttackRange(
        float amount
    )
    {
        // Increases the distance where enemies can be attacked.
        attackRange += amount;
    }

    public void IncreaseAttackSpeed(
        float amount
    )
    {
        // Reduces the cooldown to make attacks faster.
        attackCooldown -= amount;

        // Prevents the cooldown from becoming too small.
        attackCooldown =
            Mathf.Max(
                0.1f,
                attackCooldown
            );
    }

    private void OnDrawGizmosSelected()
    {
        // Shows the attack range in the Unity Scene view.
        Gizmos.DrawWireSphere(
            transform.position,
            attackRange
        );
    }
}