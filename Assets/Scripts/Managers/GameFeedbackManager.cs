using UnityEngine;

public class GameFeedbackManager : MonoBehaviour
{
    [Header("Audio Source")]
    [SerializeField] private AudioSource audioSource;

    [Header("Collectibles")]
    [SerializeField] private AudioClip goodWasteClip;
    [SerializeField] private AudioClip badWasteClip;
    [SerializeField] private AudioClip collectionCompleteClip;

    [Header("Player")]
    [SerializeField] private AudioClip playerDamageClip;
    [SerializeField] private AudioClip playerDeathClip;
    [SerializeField] private AudioClip dashClip;
    [SerializeField] private AudioClip jumpClip;

    [Header("Enemies")]
    [SerializeField] private AudioClip enemyShootClip;

    [Header("Optional VFX")]
    [SerializeField] private GameObject goodWasteVFX;
    [SerializeField] private GameObject badWasteVFX;
    [SerializeField] private GameObject dashVFX;
    [SerializeField] private GameObject deathVFX;
    [SerializeField] private GameObject collectionCompleteVFX;

    private void Awake()
    {
        // Finds the AudioSource if it was not assigned manually.
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }
    }

    private void PlayClip(AudioClip clip)
    {
        // Plays the selected sound if both references are available.
        if (audioSource != null && clip != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }

    private void SpawnVFX(GameObject vfxPrefab, Vector3 position)
    {
        // Creates a visual effect at the selected position.
        if (vfxPrefab != null)
        {
            Instantiate(vfxPrefab, position, Quaternion.identity);
        }
    }

    public void PlayGoodWasteFeedback(Vector3 position)
    {
        // Plays feedback when good waste is collected.
        PlayClip(goodWasteClip);
        SpawnVFX(goodWasteVFX, position);
    }

    public void PlayBadWasteFeedback(Vector3 position)
    {
        // Plays feedback when bad waste is collected.
        PlayClip(badWasteClip);
        SpawnVFX(badWasteVFX, position);
    }

    public void PlayCollectionCompleteFeedback(Vector3 position)
    {
        // Plays feedback when the collection goal is completed.
        PlayClip(collectionCompleteClip);
        SpawnVFX(collectionCompleteVFX, position);
    }

    public void PlayPlayerDamageFeedback()
    {
        // Plays the sound used when the player receives damage.
        PlayClip(playerDamageClip);
    }

    public void PlayPlayerDeathFeedback(Vector3 position)
    {
        // Plays the sound and effect used when the player dies.
        PlayClip(playerDeathClip);
        SpawnVFX(deathVFX, position);
    }

    public void PlayDashFeedback(Vector3 position)
    {
        // Plays the dash sound and visual effect.
        PlayClip(dashClip);
        SpawnVFX(dashVFX, position);
    }

    public void PlayJumpFeedback()
    {
        // Plays the sound used when the player jumps.
        PlayClip(jumpClip);
    }

    public void PlayEnemyShootFeedback()
    {
        // Plays the sound used when a ranged enemy shoots.
        PlayClip(enemyShootClip);
    }
}