using UnityEngine;
using UnityEngine.SceneManagement;

public class GameProgressManager : MonoBehaviour
{
    public static GameProgressManager Instance { get; private set; }

    [Header("Scene Names")]
    [SerializeField] private string mainMenuScene = "MainMenu";
    [SerializeField] private string level1Scene = "MainArena";
    [SerializeField] private string level2Scene = "Level2";
    [SerializeField] private string level3Scene = "Level3";
    [SerializeField] private string finalVictoryScene = "FinalVictory";

    private int currentLevel = 1;

    public int CurrentLevel => currentLevel;

    private void Awake()
    {
        // Prevents having more than one progress manager.
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        // Saves this object as the main progress manager.
        Instance = this;

        // Keeps this object active when changing scenes.
        DontDestroyOnLoad(gameObject);

        // Detects which level is currently loaded.
        DetectCurrentLevel();
    }

    private void DetectCurrentLevel()
    {
        // Gets the name of the active scene.
        string currentScene =
            SceneManager.GetActiveScene().name;

        // Updates the current level depending on the scene.
        if (currentScene == level1Scene)
        {
            currentLevel = 1;
        }
        else if (currentScene == level2Scene)
        {
            currentLevel = 2;
        }
        else if (currentScene == level3Scene)
        {
            currentLevel = 3;
        }
    }

    public void StartNewGame()
    {
        // Starts the game from the first level.
        currentLevel = 1;

        // Makes sure the game is not paused.
        Time.timeScale = 1f;

        SceneManager.LoadScene(level1Scene);
    }

    public void CompleteLevel()
    {
        // Restores normal time before changing scenes.
        Time.timeScale = 1f;

        // Loads Level 2 after completing the first level.
        if (currentLevel == 1)
        {
            currentLevel = 2;

            SceneManager.LoadScene(level2Scene);

            return;
        }

        // Loads Level 3 after completing the second level.
        if (currentLevel == 2)
        {
            currentLevel = 3;

            SceneManager.LoadScene(level3Scene);

            return;
        }

        // Loads the final victory scene after the last level.
        if (currentLevel == 3)
        {
            SceneManager.LoadScene(
                finalVictoryScene
            );
        }
    }

    public void ReturnToMainMenu()
    {
        // Restores normal time before returning to the menu.
        Time.timeScale = 1f;

        // Resets the level progress.
        currentLevel = 1;

        SceneManager.LoadScene(
            mainMenuScene
        );
    }

    public void ResetProgress()
    {
        // Resets the game progress to the first level.
        currentLevel = 1;

        // Makes sure the game is not paused.
        Time.timeScale = 1f;
    }
}