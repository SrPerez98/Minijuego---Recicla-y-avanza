using UnityEngine;
using UnityEngine.SceneManagement;

public class BossManager : MonoBehaviour
{
    [Header("Boss Settings")]
    [SerializeField] private GameObject bossPrefab;
    [SerializeField] private Transform bossSpawnPoint;

    [Header("Game Systems")]
    [SerializeField] private EnemySpawner enemySpawner;
    [SerializeField] private WasteSpawner wasteSpawner;

    [Header("Level Complete UI")]
    [SerializeField] private GameObject levelCompletePanel;

    [Header("Final Level")]
    [SerializeField] private bool isFinalLevel = false;
    [SerializeField] private string loadingScene = "LoadingScreen";

    private GameObject currentBoss;

    private bool bossSpawned = false;
    private bool levelCompleted = false;

    public bool BossSpawned => bossSpawned;

    private void Start()
    {
        // Finds the enemy spawner if it was not assigned manually.
        if (enemySpawner == null)
        {
            enemySpawner =
                FindAnyObjectByType<EnemySpawner>();
        }

        // Finds the waste spawner if it was not assigned manually.
        if (wasteSpawner == null)
        {
            wasteSpawner =
                FindAnyObjectByType<WasteSpawner>();
        }

        // Hides the level complete panel at the beginning.
        if (levelCompletePanel != null)
        {
            levelCompletePanel.SetActive(false);
        }
    }

    public void StartBossFight()
    {
        // Prevents the boss fight from starting more than once.
        if (bossSpawned || levelCompleted)
        {
            return;
        }

        bossSpawned = true;

        StopNormalGameSystems();
        RemoveExistingEnemies();
        SpawnBoss();

        Debug.Log("Boss fight started.");
    }

    private void StopNormalGameSystems()
    {
        // Stops normal enemies from spawning.
        if (enemySpawner != null)
        {
            enemySpawner.StopAllCoroutines();
            enemySpawner.CancelInvoke();
            enemySpawner.enabled = false;
        }

        // Stops waste from spawning.
        if (wasteSpawner != null)
        {
            wasteSpawner.StopAllCoroutines();
            wasteSpawner.CancelInvoke();
            wasteSpawner.enabled = false;
        }
    }

    private void RemoveExistingEnemies()
    {
        // Finds all normal enemies in the scene.
        EnemyHealth[] enemies =
            FindObjectsByType<EnemyHealth>(
                FindObjectsSortMode.None
            );

        foreach (EnemyHealth enemy in enemies)
        {
            if (enemy != null)
            {
                Destroy(enemy.gameObject);
            }
        }

        Debug.Log("Normal enemies removed.");
    }

    private void SpawnBoss()
    {
        if (bossPrefab == null)
        {
            Debug.LogError(
                "Boss prefab is not assigned."
            );

            return;
        }

        if (bossSpawnPoint == null)
        {
            Debug.LogError(
                "Boss spawn point is not assigned."
            );

            return;
        }

        // Creates the boss at the selected position.
        currentBoss =
            Instantiate(
                bossPrefab,
                bossSpawnPoint.position,
                Quaternion.identity
            );

        currentBoss.SetActive(true);
    }

    public void BossDefeated()
    {
        // Prevents completing the level more than once.
        if (levelCompleted)
        {
            return;
        }

        levelCompleted = true;

        Debug.Log(
            "Boss defeated. Level completed."
        );

        ShowLevelCompleteScreen();
    }

    private void ShowLevelCompleteScreen()
    {
        // Pauses gameplay while the panel is visible.
        Time.timeScale = 0f;

        if (levelCompletePanel != null)
        {
            levelCompletePanel.SetActive(true);
        }
        else
        {
            Debug.LogWarning(
                "Level Complete Panel is not assigned."
            );
        }
    }

    public void ContinueToNextLevel()
    {
        // Used by Level 1 and Level 2.
        if (isFinalLevel)
        {
            return;
        }

        Time.timeScale = 1f;

        if (GameProgressManager.Instance != null)
        {
            GameProgressManager.Instance
                .CompleteLevel();
        }
        else
        {
            Debug.LogWarning(
                "GameProgressManager not found."
            );
        }
    }

    public void PlayAgain()
    {
        // Starts a completely new game.
        Time.timeScale = 1f;

        if (GameProgressManager.Instance != null)
        {
            GameProgressManager.Instance
                .ResetProgress();
        }

        // Returns to the loading screen before Level 1.
        SceneManager.LoadScene(
            loadingScene
        );
    }

    public void ReturnToMainMenu()
    {
        // Returns to the main menu and clears progress.
        Time.timeScale = 1f;

        if (GameProgressManager.Instance != null)
        {
            GameProgressManager.Instance
                .ReturnToMainMenu();
        }
        else
        {
            SceneManager.LoadScene(
                "MainMenu"
            );
        }
    }
}