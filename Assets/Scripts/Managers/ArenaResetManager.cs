using UnityEngine;

public class ArenaResetManager : MonoBehaviour
{
    [Header("Spawner References")]
    [SerializeField] private EnemySpawner enemySpawner;
    [SerializeField] private WasteSpawner wasteSpawner;

    public void ResetArena()
    {
        // Removes all active objects from the arena.
        ClearEnemies();
        ClearProjectiles();
        ClearWaste();

        // Restarts the enemy and waste spawners.
        ResetSpawners();

        Debug.Log("Arena reset completed.");
    }

    private void ClearEnemies()
    {
        // Finds and removes all melee enemies.
        MeleeEnemy[] meleeEnemies =
            FindObjectsByType<MeleeEnemy>(
                FindObjectsInactive.Exclude
            );

        foreach (MeleeEnemy enemy in meleeEnemies)
        {
            Destroy(enemy.gameObject);
        }

        // Finds and removes all ranged enemies.
        RangedEnemy[] rangedEnemies =
            FindObjectsByType<RangedEnemy>(
                FindObjectsInactive.Exclude
            );

        foreach (RangedEnemy enemy in rangedEnemies)
        {
            Destroy(enemy.gameObject);
        }
    }

    private void ClearProjectiles()
    {
        // Finds and removes all enemy projectiles.
        EnemyProjectile[] projectiles =
            FindObjectsByType<EnemyProjectile>(
                FindObjectsInactive.Exclude
            );

        foreach (EnemyProjectile projectile in projectiles)
        {
            Destroy(projectile.gameObject);
        }
    }

    private void ClearWaste()
    {
        // Finds and removes all waste objects from the arena.
        CollectibleItem[] wasteItems =
            FindObjectsByType<CollectibleItem>(
                FindObjectsInactive.Exclude
            );

        foreach (CollectibleItem waste in wasteItems)
        {
            Destroy(waste.gameObject);
        }
    }

    private void ResetSpawners()
    {
        // Restarts the enemy spawner.
        if (enemySpawner != null)
        {
            enemySpawner.ResetSpawner();
        }

        // Restarts the waste spawner.
        if (wasteSpawner != null)
        {
            wasteSpawner.ResetSpawner();
        }
    }
}