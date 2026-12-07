using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    public void PlayGame()
    {
        // Opens the loading screen before starting the game.
        SceneManager.LoadScene("LoadingScreen");
    }

    public void OpenSettings()
    {
        // Temporary message until the settings menu is implemented.
        Debug.Log("Settings menu not implemented yet.");
    }

    public void ExitGame()
    {
        // Shows a message before closing the game.
        Debug.Log("Game closed.");

        // Closes the application in the final build.
        Application.Quit();
    }
}