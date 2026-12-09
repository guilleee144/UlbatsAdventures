using UnityEngine;

// Lily pickup. Needs a Collider 2D with "Is Trigger" enabled.
public class Collectible : MonoBehaviour
{
    public AudioClip pickupSound;
    bool collected;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (collected) return;

        PlayerHealth health = other.GetComponentInParent<PlayerHealth>();
        if (health == null) return;

        collected = true;               // prevents the lily from being counted twice
        SFX.Play(pickupSound);
        health.CollectLily();
        Destroy(gameObject);
    }
}
