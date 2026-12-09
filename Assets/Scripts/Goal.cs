using UnityEngine;
using UnityEngine.SceneManagement;

// End of the level. Needs a Collider 2D with "Is Trigger" enabled.
// If "nextScene" has a name, it loads that level. If it is empty, this is the last level: Victory.
public class Goal : MonoBehaviour
{
    public string nextScene = "";

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponentInParent<PlayerHealth>() == null) return;

        if (!string.IsNullOrEmpty(nextScene))
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(nextScene);
        }
        else if (GameManager.Instance != null)
        {
            GameManager.Instance.Victory();
        }
    }
}
