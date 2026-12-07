using UnityEngine;

public class UIAudioManager : MonoBehaviour
{
    public static UIAudioManager Instance { get; private set; }

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip clickClip;
    [SerializeField] private AudioClip hoverClip;

    private void Awake()
    {
        // Prevents having more than one UI audio manager.
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        // Saves this object as the main UI audio manager.
        Instance = this;

        // Keeps the audio manager active when changing scenes.
        DontDestroyOnLoad(gameObject);

        // Finds the AudioSource if it was not assigned manually.
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }
    }

    public void PlayClick()
    {
        // Plays the sound used when a UI button is clicked.
        if (audioSource != null && clickClip != null)
        {
            audioSource.PlayOneShot(clickClip);
        }
    }

    public void PlayHover()
    {
        // Plays the sound used when the pointer enters a UI button.
        if (audioSource != null && hoverClip != null)
        {
            audioSource.PlayOneShot(hoverClip);
        }
    }
}