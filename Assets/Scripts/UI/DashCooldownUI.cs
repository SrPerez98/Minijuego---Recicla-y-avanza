using UnityEngine;
using UnityEngine.UI;

public class DashCooldownUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Image dashImage;
    [SerializeField] private PlayerController playerController;

    [Header("Dash Sprites")]
    [SerializeField] private Sprite readySprite;
    [SerializeField] private Sprite[] cooldownSprites;

    private void Update()
    {
        // Updates the dash sprite every frame.
        UpdateDashSprite();
    }

    private void UpdateDashSprite()
    {
        // Stops if the required references are missing.
        if (dashImage == null || playerController == null)
        {
            return;
        }

        float cooldown =
            playerController.DashCooldownNormalized;

        // Shows the ready sprite when the dash can be used again.
        if (cooldown <= 0f)
        {
            if (readySprite != null)
            {
                dashImage.sprite = readySprite;
            }

            return;
        }

        // Stops if no cooldown sprites were assigned.
        if (
            cooldownSprites == null ||
            cooldownSprites.Length == 0
        )
        {
            return;
        }

        // Converts the cooldown value into the correct sprite frame.
        float progress = 1f - cooldown;

        int frameIndex =
            Mathf.FloorToInt(
                progress * cooldownSprites.Length
            );

        frameIndex =
            Mathf.Clamp(
                frameIndex,
                0,
                cooldownSprites.Length - 1
            );

        dashImage.sprite =
            cooldownSprites[frameIndex];
    }
}