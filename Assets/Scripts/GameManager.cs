using UnityEngine;
using UnityEngine.SceneManagement;

// Handles the end of a level: Game Over and Victory.
// Goes on an empty object in every level scene.
public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("UI panels")]
    public GameObject gameOverPanel;
    public GameObject victoryPanel;

    [Header("Sounds")]
    public AudioClip victorySound;
    public AudioClip gameOverSound;

    [Header("Scene names")]
    public string gameScene = "Level1";
    public string menuScene = "Menu";

    bool ended;

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
    }

    void Start()
    {
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        if (victoryPanel != null) victoryPanel.SetActive(false);
    }

    public void GameOver()
    {
        if (ended) return;
        ended = true;
        if (gameOverPanel != null) gameOverPanel.SetActive(true);
        SFX.Play(gameOverSound);
        Time.timeScale = 0f;
    }

    public void Victory()
    {
        if (ended) return;
        ended = true;
        if (victoryPanel != null) victoryPanel.SetActive(true);
        SFX.Play(victorySound);
        Time.timeScale = 0f;
    }

    // Button: restart the current level
    public void Retry()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // Button on the Victory screen: start again from the first level
    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(gameScene);
    }

    // Button: go back to the main menu
    public void GoToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(menuScene);
    }
}
