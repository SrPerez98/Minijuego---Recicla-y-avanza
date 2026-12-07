using UnityEngine;
using UnityEngine.UI;

public class HealthHeartsUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private Image[] hearts;

    private void Update()
    {
        // Updates the heart icons every frame.
        UpdateHearts();
    }

    private void UpdateHearts()
    {
        // Stops if the required references are missing.
        if (playerHealth == null || hearts == null)
        {
            return;
        }

        // Checks each heart in the UI.
        for (int i = 0; i < hearts.Length; i++)
        {
            if (hearts[i] == null)
            {
                continue;
            }

            // Shows a heart only if the player still has that health point.
            hearts[i].enabled =
                i < playerHealth.CurrentHealth;
        }
    }
}