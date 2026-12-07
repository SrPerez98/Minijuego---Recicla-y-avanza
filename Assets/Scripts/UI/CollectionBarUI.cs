using UnityEngine;
using UnityEngine.UI;

public class CollectionBarUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Image collectionFill;
    [SerializeField] private CollectionManager collectionManager;

    private void Update()
    {
        // Updates the collection bar every frame.
        UpdateCollectionBar();
    }

    private void UpdateCollectionBar()
    {
        // Stops if the required references are missing.
        if (collectionFill == null || collectionManager == null)
        {
            return;
        }

        // Calculates the current collection progress.
        float fillValue =
            collectionManager.CurrentCollection /
            collectionManager.MaxCollection;

        // Updates the visual fill of the progress bar.
        collectionFill.fillAmount = fillValue;
    }
}