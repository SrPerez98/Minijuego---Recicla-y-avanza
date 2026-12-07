using UnityEngine;

public class UpgradeManager : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private GameObject upgradePanel;
    [SerializeField] private GameObject darkOverlay;

    [Header("Game References")]
    [SerializeField] private CollectionManager collectionManager;
    [SerializeField] private PlayerController playerController;
    [SerializeField] private WasteSpawner wasteSpawner;
    [SerializeField] private ArenaResetManager arenaResetManager;
    [SerializeField] private BossManager bossManager;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip upgradeSelectionClip;

    [Header("Upgrade Values")]
    [SerializeField] private float magnetIncrease = 1.5f;
    [SerializeField] private float goodWasteIncrease = 0.1f;
    [SerializeField] private float collectionRangeIncrease = 0.25f;

    private void Awake()
    {
        // Finds the AudioSource if it was not assigned manually.
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }
    }

    private void Start()
    {
        // Hides the upgrade panel when the level starts.
        if (upgradePanel != null)
        {
            upgradePanel.SetActive(false);
        }

        // Hides the dark background at the beginning.
        if (darkOverlay != null)
        {
            darkOverlay.SetActive(false);
        }

        // Finds the BossManager if it was not assigned manually.
        if (bossManager == null)
        {
            bossManager =
                FindAnyObjectByType<BossManager>();
        }
    }

    public void OpenUpgradePanel()
    {
        // Shows the dark background behind the upgrade menu.
        if (darkOverlay != null)
        {
            darkOverlay.SetActive(true);
        }

        // Shows the upgrade options.
        if (upgradePanel != null)
        {
            upgradePanel.SetActive(true);
        }

        // Pauses the game while the player chooses an upgrade.
        Time.timeScale = 0f;
    }

    public void SelectMagnet()
    {
        // Plays the upgrade selection sound.
        PlayUpgradeSelectionSound();

        // Increases the player's magnet radius.
        if (playerController != null)
        {
            playerController.IncreaseMagnetRadius(
                magnetIncrease
            );
        }

        FinishUpgradeSelection();
    }

    public void SelectGoodWaste()
    {
        // Plays the upgrade selection sound.
        PlayUpgradeSelectionSound();

        // Increases the chance of spawning good waste.
        if (wasteSpawner != null)
        {
            wasteSpawner.IncreaseGoodWasteChance(
                goodWasteIncrease
            );
        }

        FinishUpgradeSelection();
    }

    public void SelectCollectionRange()
    {
        // Plays the upgrade selection sound.
        PlayUpgradeSelectionSound();

        // Increases the player's collection radius.
        if (playerController != null)
        {
            playerController.IncreaseCollectionRadius(
                collectionRangeIncrease
            );
        }

        FinishUpgradeSelection();
    }

    private void PlayUpgradeSelectionSound()
    {
        // Plays the sound used when an upgrade is selected.
        if (
            audioSource != null &&
            upgradeSelectionClip != null
        )
        {
            audioSource.PlayOneShot(
                upgradeSelectionClip
            );
        }
    }

    private void FinishUpgradeSelection()
    {
        // Closes the upgrade panel.
        if (upgradePanel != null)
        {
            upgradePanel.SetActive(false);
        }

        // Hides the dark background.
        if (darkOverlay != null)
        {
            darkOverlay.SetActive(false);
        }

        // Resumes the game after selecting an upgrade.
        Time.timeScale = 1f;

        // Starts the boss fight.
        if (bossManager != null)
        {
            bossManager.StartBossFight();
        }
        else
        {
            Debug.LogWarning(
                "BossManager not found."
            );
        }
    }
}