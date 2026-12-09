using UnityEngine;
using UnityEngine.UI;

// Plays a click sound when the button is pressed. Add it to the button object.
[RequireComponent(typeof(Button))]
public class ButtonSound : MonoBehaviour
{
    public AudioClip clickSound;
    [Range(0f, 1f)] public float volume = 0.8f;

    void Awake()
    {
        GetComponent<Button>().onClick.AddListener(() => SFX.Play(clickSound, volume));
    }
}
