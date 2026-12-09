using UnityEngine;
using UnityEngine.UI;

// Animates a UI Image by switching between several sprites.
[RequireComponent(typeof(Image))]
public class UIFlipbook : MonoBehaviour
{
    public Sprite[] frames;
    public float secondsPerFrame = 0.5f;

    Image img;
    float timer;
    int index;

    void Awake()
    {
        img = GetComponent<Image>();
    }

    void OnEnable()
    {
        index = 0;
        timer = 0f;
        if (frames != null && frames.Length > 0) img.sprite = frames[0];
    }

    void Update()
    {
        if (frames == null || frames.Length < 2) return;

        timer += Time.unscaledDeltaTime;
        if (timer >= secondsPerFrame)
        {
            timer = 0f;
            index = (index + 1) % frames.Length;
            img.sprite = frames[index];
        }
    }
}
