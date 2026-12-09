using UnityEngine;

// For spikes and projectiles. Needs a Collider 2D with "Is Trigger" enabled.
public class Hazard : MonoBehaviour
{
    public bool destroyOnHit = false;   // enable this on projectiles

    void OnTriggerEnter2D(Collider2D other)
    {
        PlayerHealth health = other.GetComponentInParent<PlayerHealth>();
        if (health == null) return;

        health.TakeDamage();
        if (destroyOnHit) Destroy(gameObject);
    }
}
