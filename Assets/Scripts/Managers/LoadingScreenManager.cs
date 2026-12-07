using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadingScreenManager : MonoBehaviour
{
    [Header("Loading Settings")]
    [SerializeField] private float loadingDuration = 2.5f;

    [Header("Scene")]
    [SerializeField] private string nextScene = "LvlIntro";

    private void Start()
    {
        // Starts the loading sequence when the scene opens.
        StartCoroutine(LoadNextScene());
    }

    private IEnumerator LoadNextScene()
    {
        // Keeps the loading screen visible for a short time.
        yield return new WaitForSeconds(loadingDuration);

        // Opens the next scene automatically.
        SceneManager.LoadScene(nextScene);
    }
}