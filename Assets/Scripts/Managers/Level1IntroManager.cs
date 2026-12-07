using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelIntroManager : MonoBehaviour
{
    [Header("Scene")]
    [SerializeField] private string nextScene = "MainArena";

    public void ContinueToLevel()
    {
        // Makes sure the game is running normally.
        Time.timeScale = 1f;

        // Opens the first gameplay level.
        SceneManager.LoadScene(nextScene);
    }
}