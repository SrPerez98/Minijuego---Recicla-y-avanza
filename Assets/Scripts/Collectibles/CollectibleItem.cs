using UnityEngine;

public class CollectibleItem : MonoBehaviour
{
    public enum WasteType
    {
        Good,
        Bad
    }

    [Header("Waste Settings")]
    [SerializeField] private WasteType wasteType;
    [SerializeField] private float collectionValue = 10f;

    [Header("Lifetime")]
    [SerializeField] private float lifetime = 12f;

    [Header("Magnet Settings")]
    [SerializeField] private float magnetSpeed = 4f;

    private CollectionManager collectionManager;
    private WasteSpawner wasteSpawner;

    private PlayerController playerController;
    private Transform playerTransform;

    private GameFeedbackManager feedbackManager;

    private float lifetimeTimer;
    private bool isBeingDestroyed = false;

    private void Start()
    {
        // Starts the lifetime timer for this collectible.
        lifetimeTimer = lifetime;

        // Finds the managers and player used by the collectible.
        collectionManager =
            FindAnyObjectByType<
                CollectionManager
            >();

        playerController =
            FindAnyObjectByType<
                PlayerController
            >();

        feedbackManager =
            FindAnyObjectByType<
                GameFeedbackManager
            >();

        if (playerController != null)
        {
            playerTransform =
                playerController.transform;
        }
    }

    private void Update()
    {
        // Updates magnet movement and collectible lifetime.
        HandleMagnet();
        HandleLifetime();
    }

    public void SetSpawner(
        WasteSpawner spawner
    )
    {
        // Saves the spawner that created this collectible.
        wasteSpawner = spawner;
    }

    private void HandleLifetime()
    {
        // Stops the timer if the collectible is already being removed.
        if (isBeingDestroyed)
        {
            return;
        }

        lifetimeTimer -= Time.deltaTime;

        // Removes the collectible when its lifetime reaches zero.
        if (lifetimeTimer <= 0f)
        {
            ExpireCollectible();
        }
    }

    private void ExpireCollectible()
    {
        if (isBeingDestroyed)
        {
            return;
        }

        isBeingDestroyed = true;

        // Updates the spawner count before destroying the object.
        if (wasteSpawner != null)
        {
            wasteSpawner
                .NotifyWasteCollected();
        }

        Destroy(gameObject);
    }

    private void HandleMagnet()
    {
        // The magnet only affects good waste.
        if (wasteType != WasteType.Good)
        {
            return;
        }

        if (
            playerController == null ||
            playerTransform == null
        )
        {
            return;
        }

        float magnetRadius =
            playerController.MagnetRadius;

        // Stops if the player does not have a magnet upgrade.
        if (magnetRadius <= 0f)
        {
            return;
        }

        float distance =
            Vector2.Distance(
                transform.position,
                playerTransform.position
            );

        // Moves the collectible toward the player when it enters the magnet range.
        if (distance <= magnetRadius)
        {
            transform.position =
                Vector2.MoveTowards(
                    transform.position,
                    playerTransform.position,
                    magnetSpeed *
                    Time.deltaTime
                );
        }
    }

    private void OnTriggerEnter2D(
        Collider2D other
    )
    {
        // Prevents the collectible from being processed twice.
        if (isBeingDestroyed)
        {
            return;
        }

        // Only the player can collect the object.
        if (!other.CompareTag("Player"))
        {
            return;
        }

        if (collectionManager == null)
        {
            Debug.LogWarning(
                "CollectionManager not found."
            );

            return;
        }

        isBeingDestroyed = true;

        Vector3 effectPosition =
            transform.position;

        if (wasteType == WasteType.Good)
        {
            // Good waste increases the collection progress.
            collectionManager
                .AddCollection(
                    collectionValue
                );

            if (feedbackManager != null)
            {
                feedbackManager
                    .PlayGoodWasteFeedback(
                        effectPosition
                    );
            }

            Debug.Log(
                "Good waste collected."
            );
        }
        else
        {
            // Bad waste reduces the collection progress.
            collectionManager
                .RemoveCollection(
                    collectionValue
                );

            if (feedbackManager != null)
            {
                feedbackManager
                    .PlayBadWasteFeedback(
                        effectPosition
                    );
            }

            Debug.Log(
                "Bad waste collected."
            );
        }

        // Updates the amount of waste currently active in the scene.
        if (wasteSpawner != null)
        {
            wasteSpawner
                .NotifyWasteCollected();
        }

        Destroy(gameObject);
    }
}