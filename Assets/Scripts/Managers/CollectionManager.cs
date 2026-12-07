using UnityEngine;

public class CollectionManager : MonoBehaviour
{
    [Header("Collection Settings")]
    [SerializeField] private float maxCollection = 100f;
    [SerializeField] private float currentCollection = 0f;

    [Header("References")]
    [SerializeField] private UpgradeManager upgradeManager;

    private GameFeedbackManager feedbackManager;
    private PlayerController playerController;

    private bool collectionCompleted = false;

    public float CurrentCollection =>
        currentCollection;

    public float MaxCollection =>
        maxCollection;

    private void Start()
    {
        // Finds the managers and player needed for collection feedback.
        feedbackManager =
            FindAnyObjectByType<GameFeedbackManager>();

        playerController =
            FindAnyObjectByType<PlayerController>();
    }

    public void AddCollection(float amount)
    {
        // Stops adding progress after the collection is completed.
        if (collectionCompleted)
        {
            return;
        }

        // Adds the collected amount to the current progress.
        currentCollection += amount;

        // Keeps the value between zero and the maximum.
        currentCollection =
            Mathf.Clamp(
                currentCollection,
                0f,
                maxCollection
            );

        Debug.Log(
            "Collection progress: " +
            currentCollection
        );

        // Checks if the collection goal was reached.
        CheckCollectionComplete();
    }

    public void RemoveCollection(float amount)
    {
        // Stops changing progress after the collection is completed.
        if (collectionCompleted)
        {
            return;
        }

        // Removes progress when bad waste is collected.
        currentCollection -= amount;

        // Prevents the collection value from going below zero.
        currentCollection =
            Mathf.Clamp(
                currentCollection,
                0f,
                maxCollection
            );

        Debug.Log(
            "Collection progress: " +
            currentCollection
        );
    }

    private void CheckCollectionComplete()
    {
        // Continues normally until the maximum collection is reached.
        if (currentCollection < maxCollection)
        {
            return;
        }

        collectionCompleted = true;

        Debug.Log(
            "Collection complete!"
        );

        // Plays the completion feedback near the player.
        if (feedbackManager != null)
        {
            Vector3 position =
                transform.position;

            if (playerController != null)
            {
                position =
                    playerController
                        .transform.position;
            }

            feedbackManager
                .PlayCollectionCompleteFeedback(
                    position
                );
        }

        // Opens the upgrade panel after completing the collection.
        if (upgradeManager != null)
        {
            upgradeManager
                .OpenUpgradePanel();
        }
        else
        {
            Debug.LogWarning(
                "UpgradeManager not assigned."
            );
        }
    }

    public void ResetCollection()
    {
        // Restores the collection values for a new round.
        currentCollection = 0f;
        collectionCompleted = false;

        Debug.Log(
            "Collection reset."
        );
    }
}