using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

// Player lives. Dashing makes the player intangible.
public class PlayerHealth : MonoBehaviour
{
    public int lives = 3;
    public int maxLives = 5;
    public int liliesPerLife = 10;     // every 10 lilies give an extra life
    public float invulnerableTime = 1.5f;

    [Header("Sounds")]
    public AudioClip hitSound;
    public AudioClip lifeUpSound;

    [Header("Checkpoints")]
    public bool respawnAtCheckpointOnHit = true;   // if enabled, losing a life sends you back to the last checkpoint

    [Header("Falling")]
    public float fallY = -8f;          // below this height the player has fallen into the void

    public int Lilies { get; private set; }
    public bool IsDead { get; private set; }

    PlayerController controller;
    Rigidbody2D rb;
    SpriteRenderer sr;
    bool invulnerable;
    Vector3 respawnPoint;

    void Awake()
    {
        controller = GetComponent<PlayerController>();
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        respawnPoint = transform.position;
    }

    void Update()
    {
        if (!IsDead && !invulnerable && transform.position.y < fallY)
            FallIntoVoid();
    }

    public void SetCheckpoint(Vector3 position)
    {
        respawnPoint = position;
    }

    public void TakeDamage()
    {
        if (IsDead || invulnerable) return;
        if (controller != null && controller.IsDashing) return;   // dashing dodges the damage

        lives--;
        SFX.Play(hitSound);
        Debug.Log("[Ulbat] Lost a life from a HIT at x=" + transform.position.x.ToString("F1") + ". Lives left: " + lives);
        if (lives <= 0)
        {
            Die();
            return;
        }
        if (respawnAtCheckpointOnHit)
        {
            Teleport(respawnPoint);
        }
        StartCoroutine(Blink());
    }

    void FallIntoVoid()
    {
        lives--;
        SFX.Play(hitSound);
        Debug.Log("[Ulbat] Lost a life from a FALL at x=" + transform.position.x.ToString("F1") + ". Lives left: " + lives);
        if (lives <= 0)
        {
            Die();
            return;
        }
        Teleport(respawnPoint);
        invulnerable = true;            // prevents the same fall from being counted several times
        StartCoroutine(Blink());
    }

    // Moves the transform and the physics body at the same time
    void Teleport(Vector3 position)
    {
        transform.position = position;
        if (rb != null)
        {
            rb.position = position;
            rb.linearVelocity = Vector2.zero;
        }
    }

    public void CollectLily()
    {
        Lilies++;
        if (Lilies % liliesPerLife == 0 && lives < maxLives)
        {
            lives++;
            SFX.Play(lifeUpSound);
        }
    }

    void Die()
    {
        IsDead = true;
        if (GameManager.Instance != null)
            GameManager.Instance.GameOver();
        else
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // Blinks the sprite while the player is invulnerable
    IEnumerator Blink()
    {
        invulnerable = true;
        float t = 0f;
        while (t < invulnerableTime)
        {
            sr.enabled = !sr.enabled;
            yield return new WaitForSeconds(0.1f);
            t += 0.1f;
        }
        sr.enabled = true;
        invulnerable = false;
    }
}
