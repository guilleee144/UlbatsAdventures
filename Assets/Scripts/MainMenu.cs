using UnityEngine;
using UnityEngine.SceneManagement;

// Main menu: play, how to play and quit.
public class MainMenu : MonoBehaviour
{
    [Header("Panels (main menu only)")]
    public GameObject menuPanel;
    public GameObject howToPlayPanel;

    [Header("Scene names")]
    public string gameScene = "Level1";
    public string menuScene = "Menu";

    void Start()
    {
        Time.timeScale = 1f;
        if (menuPanel != null) menuPanel.SetActive(true);
        if (howToPlayPanel != null) howToPlayPanel.SetActive(false);
    }

    public void Play()
    {
        SceneManager.LoadScene(gameScene);
    }

    public void GoToMenu()
    {
        SceneManager.LoadScene(menuScene);
    }

    public void Retry()
    {
        SceneManager.LoadScene(gameScene);
    }

    public void ShowHowToPlay()
    {
        menuPanel.SetActive(false);
        howToPlayPanel.SetActive(true);
    }

    public void Back()
    {
        howToPlayPanel.SetActive(false);
        menuPanel.SetActive(true);
    }

    public void Quit()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
