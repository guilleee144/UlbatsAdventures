using UnityEngine;

// Character animation: alternates the frames while running on the ground.
[RequireComponent(typeof(SpriteRenderer), typeof(PlayerController))]
public class PlayerAnimator : MonoBehaviour
{
    public Sprite idleSprite;          // back foot forward (standing)
    public Sprite runSprite;           // front foot forward
    public float secondsPerFrame = 0.15f;

    SpriteRenderer sr;
    PlayerController player;
    float timer;
    bool showRun;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        player = GetComponent<PlayerController>();
    }

    void Update()
    {
        if (idleSprite == null || runSprite == null) return;

        // In the air or dashing: fixed sprite with the front foot forward
        if (!player.IsGrounded() || player.IsDashing)
        {
            sr.sprite = runSprite;
            return;
        }

        // On the ground: alternate between the two frames
        timer += Time.deltaTime;
        if (timer >= secondsPerFrame)
        {
            timer = 0f;
            showRun = !showRun;
        }
        sr.sprite = showRun ? runSprite : idleSprite;
    }
}
