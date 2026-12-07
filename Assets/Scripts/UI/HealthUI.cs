using TMPro;
using UnityEngine;

public class HealthUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private TMP_Text healthText;
    [SerializeField] private PlayerHealth playerHealth;

    private void Update()
    {
        // Updates the health text every frame.
        UpdateHealthText();
    }

    private void UpdateHealthText()
    {
        // Stops if the required references are missing.
        if (healthText == null || playerHealth == null)
        {
            return;
        }

        // Shows the current and maximum player health.
        healthText.text =
            "Health: " +
            playerHealth.CurrentHealth +
            " / " +
            playerHealth.MaxHealth;
    }
}