using UnityEngine;

// Checkpoint. Needs a Collider 2D with "Is Trigger" enabled.
public class Checkpoint : MonoBehaviour
{
    public AudioClip checkpointSound;
    bool activated;

    void OnTriggerEnter2D(Collider2D other)
    {
        PlayerHealth health = other.GetComponentInParent<PlayerHealth>();
        if (health == null) return;

        health.SetCheckpoint(transform.position + Vector3.up * 1f);

        // Play the sound only the first time
        if (!activated)
        {
            activated = true;
            SFX.Play(checkpointSound);
        }
    }
}
