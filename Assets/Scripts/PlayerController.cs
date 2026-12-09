using UnityEngine;
using UnityEngine.InputSystem;

// Ulbat runs to the right on his own.
// Space: short tap = jump, hold = dash (intangible).
[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float runSpeed = 4f;
    public float jumpForce = 12f;

    [Header("Dash")]
    public float holdToDash = 0.25f;   // seconds Space has to be held to dash
    public float dashSpeed = 22f;
    public float dashDuration = 0.3f;
    public float dashCooldown = 5f;

    [Header("Sounds")]
    public AudioClip jumpSound;
    public AudioClip dashSound;

    [Header("Ground")]
    public LayerMask groundLayer;

    Rigidbody2D rb;
    Collider2D col;
    float defaultGravity;

    bool holding;
    bool dashStartedThisHold;
    float holdTimer;
    float dashTimer;
    float cooldownTimer;

    // Other scripts (hazards, HUD, animation) read these
    public bool IsDashing => dashTimer > 0f;
    public float DashReady01 => 1f - Mathf.Clamp01(cooldownTimer / dashCooldown);

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        rb.freezeRotation = true;
        defaultGravity = rb.gravityScale;
    }

    void Update()
    {
        var kb = Keyboard.current;
        if (kb == null || Time.timeScale == 0f) return;   // ignore input while paused

        // Timers
        if (cooldownTimer > 0f) cooldownTimer -= Time.deltaTime;
        if (dashTimer > 0f)
        {
            dashTimer -= Time.deltaTime;
            if (dashTimer <= 0f) rb.gravityScale = defaultGravity;
        }

        // Space pressed
        if (kb.spaceKey.wasPressedThisFrame)
        {
            holding = true;
            holdTimer = 0f;
            dashStartedThisHold = false;
        }

        // Space held: once past the threshold, dash
        if (holding && kb.spaceKey.isPressed)
        {
            holdTimer += Time.deltaTime;
            if (holdTimer >= holdToDash && !dashStartedThisHold && cooldownTimer <= 0f && !IsDashing)
            {
                StartDash();
                dashStartedThisHold = true;
            }
        }

        // Space released: if it was a short tap, jump
        if (holding && kb.spaceKey.wasReleasedThisFrame)
        {
            if (holdTimer < holdToDash && IsGrounded())
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
                SFX.Play(jumpSound);
            }
            holding = false;
        }
    }

    void FixedUpdate()
    {
        float x = IsDashing ? dashSpeed : runSpeed;
        float y = IsDashing ? 0f : rb.linearVelocity.y;
        rb.linearVelocity = new Vector2(x, y);
    }

    void StartDash()
    {
        SFX.Play(dashSound);
        dashTimer = dashDuration;
        cooldownTimer = dashCooldown;
        rb.gravityScale = 0f;
    }

    public bool IsGrounded()
    {
        Bounds b = col.bounds;
        Vector2 center = new Vector2(b.center.x, b.min.y - 0.05f);
        Vector2 size = new Vector2(b.size.x * 0.9f, 0.1f);
        return Physics2D.OverlapBox(center, size, 0f, groundLayer) != null;
    }
}
