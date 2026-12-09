using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// Pause menu: Esc pauses and resumes. Goes on an object in every level scene.
public class PauseMenu : MonoBehaviour
{
    public GameObject pausePanel;
    public string menuScene = "Menu";

    bool paused;

    void Start()
    {
        if (pausePanel != null) pausePanel.SetActive(false);
    }

    void Update()
    {
        var kb = Keyboard.current;
        if (kb == null || !kb.escapeKey.wasPressedThisFrame) return;

        if (paused) Resume();
        else Pause();
    }

    public void Pause()
    {
        // Do not pause if the level has already ended (Game Over / Victory)
        if (Time.timeScale == 0f) return;

        paused = true;
        Time.timeScale = 0f;
        if (pausePanel != null) pausePanel.SetActive(true);
    }

    public void Resume()
    {
        paused = false;
        Time.timeScale = 1f;
        if (pausePanel != null) pausePanel.SetActive(false);
    }

    public void GoToMenu()
    {
        paused = false;
        Time.timeScale = 1f;
        SceneManager.LoadScene(menuScene);
    }
}
