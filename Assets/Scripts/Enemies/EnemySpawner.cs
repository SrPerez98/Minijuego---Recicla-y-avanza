using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Enemy Prefabs")]
    [SerializeField] private GameObject meleeEnemyPrefab;
    [SerializeField] private GameObject rangedEnemyPrefab;

    [Header("Spawn Settings")]
    [SerializeField] private float initialSpawnInterval = 2.3f;
    [SerializeField] private float minimumSpawnInterval = 0.6f;
    [SerializeField] private float spawnAcceleration = 0.12f;

    [Header("Enemy Progression")]
    [SerializeField] private float rangedEnemyStartTime = 12f;

    [Range(0f, 1f)]
    [SerializeField] private float rangedEnemyChance = 0.4f;

    [Header("Arena Limits")]
    [SerializeField] private float horizontalLimit = 8f;
    [SerializeField] private float verticalLimit = 4f;

    private float currentSpawnInterval;
    private float spawnTimer;
    private float gameTime;

    private void Start()
    {
        // Prepares the spawner when the level starts.
        ResetSpawner();
    }

    private void Update()
    {
        // Tracks how much time has passed in the level.
        gameTime += Time.deltaTime;

        HandleSpawning();
    }

    private void HandleSpawning()
    {
        // Reduces the timer until the next enemy appears.
        spawnTimer -= Time.deltaTime;

        if (spawnTimer <= 0f)
        {
            SpawnEnemy();

            // Makes enemies spawn faster as the game continues.
            currentSpawnInterval -= spawnAcceleration;

            // Prevents the spawn interval from becoming too short.
            currentSpawnInterval = Mathf.Max(
                currentSpawnInterval,
                minimumSpawnInterval
            );

            spawnTimer = currentSpawnInterval;
        }
    }

    private void SpawnEnemy()
    {
        // Chooses which type of enemy will be created.
        GameObject enemyPrefab = ChooseEnemyPrefab();

        if (enemyPrefab == null)
        {
            Debug.LogWarning("Enemy prefab is not assigned.");
            return;
        }

        // Gets a random position around the arena.
        Vector2 spawnPosition = GetRandomSpawnPosition();

        // Creates the enemy in the selected position.
        Instantiate(
            enemyPrefab,
            spawnPosition,
            Quaternion.identity
        );
    }

    private GameObject ChooseEnemyPrefab()
    {
        // Only melee enemies appear at the beginning.
        if (gameTime < rangedEnemyStartTime)
        {
            return meleeEnemyPrefab;
        }

        // After some time, ranged enemies can also appear.
        if (Random.value <= rangedEnemyChance)
        {
            return rangedEnemyPrefab;
        }

        return meleeEnemyPrefab;
    }

    private Vector2 GetRandomSpawnPosition()
    {
        // Chooses one of the four sides of the arena.
        int side = Random.Range(0, 4);

        switch (side)
        {
            case 0:
                // Top side.
                return new Vector2(
                    Random.Range(
                        -horizontalLimit,
                        horizontalLimit
                    ),
                    verticalLimit
                );

            case 1:
                // Bottom side.
                return new Vector2(
                    Random.Range(
                        -horizontalLimit,
                        horizontalLimit
                    ),
                    -verticalLimit
                );

            case 2:
                // Left side.
                return new Vector2(
                    -horizontalLimit,
                    Random.Range(
                        -verticalLimit,
                        verticalLimit
                    )
                );

            default:
                // Right side.
                return new Vector2(
                    horizontalLimit,
                    Random.Range(
                        -verticalLimit,
                        verticalLimit
                    )
                );
        }
    }

    public void ResetSpawner()
    {
        // Restores the original spawn values.
        currentSpawnInterval = initialSpawnInterval;
        spawnTimer = initialSpawnInterval;
        gameTime = 0f;

        enabled = true;

        Debug.Log("Enemy spawner reset.");
    }
}