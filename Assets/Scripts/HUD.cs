using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Shows the lives, the lilies and the dash recharge.
public class HUD : MonoBehaviour
{
    [Header("Player")]
    public PlayerHealth health;
    public PlayerController controller;

    [Header("UI elements")]
    public TMP_Text livesText;
    public TMP_Text liliesText;
    public Image dashFill;            // Image with Image Type = Filled

    void Update()
    {
        if (health != null)
        {
            if (livesText != null) livesText.text = "x " + health.lives;
            if (liliesText != null) liliesText.text = health.Lilies + " / " + health.liliesPerLife;
        }

        if (controller != null && dashFill != null)
            dashFill.fillAmount = controller.DashReady01;
    }
}
