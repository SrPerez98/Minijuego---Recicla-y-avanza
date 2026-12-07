using UnityEngine;

public class WasteSpawner : MonoBehaviour
{
    [Header("Waste Prefabs")]
    [SerializeField] private GameObject[] goodWastePrefabs;
    [SerializeField] private GameObject[] badWastePrefabs;

    [Header("Spawn Settings")]
    [SerializeField] private float spawnInterval = 1.6f;
    [SerializeField] private int maxWasteOnScreen = 24;
    [SerializeField, Range(0f, 1f)] private float goodWasteChance = 0.55f;

    [Header("Arena Limits")]
    [SerializeField] private float horizontalLimit = 7.5f;
    [SerializeField] private float verticalLimit = 3.5f;

    private float spawnTimer;
    private int currentWasteCount = 0;

    private void Start()
    {
        // Prepares the spawner when the level starts.
        ResetSpawner();
    }

    private void Update()
    {
        // Reduces the time until the next waste object appears.
        spawnTimer -= Time.deltaTime;

        // Spawns waste if the timer is ready and the limit was not reached.
        if (
            spawnTimer <= 0f &&
            currentWasteCount < maxWasteOnScreen
        )
        {
            SpawnWaste();
            spawnTimer = spawnInterval;
        }
    }

    private void SpawnWaste()
    {
        // Chooses a random position inside the arena limits.
        Vector2 spawnPosition =
            new Vector2(
                Random.Range(
                    -horizontalLimit,
                    horizontalLimit
                ),
                Random.Range(
                    -verticalLimit,
                    verticalLimit
                )
            );

        GameObject selectedPrefab = null;

        // Decides if the next object will be good or bad waste.
        bool spawnGoodWaste =
            Random.value <= goodWasteChance;

        if (spawnGoodWaste)
        {
            // Stops if there are no good waste prefabs assigned.
            if (
                goodWastePrefabs == null ||
                goodWastePrefabs.Length == 0
            )
            {
                return;
            }

            int randomIndex =
                Random.Range(
                    0,
                    goodWastePrefabs.Length
                );

            selectedPrefab =
                goodWastePrefabs[randomIndex];
        }
        else
        {
            // Stops if there are no bad waste prefabs assigned.
            if (
                badWastePrefabs == null ||
                badWastePrefabs.Length == 0
            )
            {
                return;
            }

            int randomIndex =
                Random.Range(
                    0,
                    badWastePrefabs.Length
                );

            selectedPrefab =
                badWastePrefabs[randomIndex];
        }

        if (selectedPrefab == null)
        {
            return;
        }

        // Creates the selected waste object in the arena.
        GameObject spawnedWaste =
            Instantiate(
                selectedPrefab,
                spawnPosition,
                Quaternion.identity
            );

        // Gives the collectible a reference to this spawner.
        CollectibleItem collectible =
            spawnedWaste.GetComponent<CollectibleItem>();

        if (collectible != null)
        {
            collectible.SetSpawner(this);
        }

        // Updates the number of waste objects currently active.
        currentWasteCount++;
    }

    public void NotifyWasteCollected()
    {
        // Reduces the active waste count when an object is removed.
        currentWasteCount--;

        // Prevents the counter from becoming negative.
        if (currentWasteCount < 0)
        {
            currentWasteCount = 0;
        }
    }

    public void IncreaseGoodWasteChance(
        float amount
    )
    {
        // Increases the probability of spawning good waste.
        goodWasteChance += amount;

        // Keeps the probability between 0 and 1.
        goodWasteChance =
            Mathf.Clamp01(
                goodWasteChance
            );
    }

    public void ResetSpawner()
    {
        // Restores the spawner values for a new round.
        currentWasteCount = 0;
        spawnTimer = spawnInterval;
        enabled = true;
    }
}