using UnityEngine;

// Fires projectiles at regular intervals while the player is nearby.
public class ProjectileSpawner : MonoBehaviour
{
    public GameObject projectilePrefab;
    public float interval = 2.5f;
    public float activeDistance = 14f;     // only fires while the player is within this distance

    Transform player;
    float timer;

    void Start()
    {
        var p = FindFirstObjectByType<PlayerController>();
        if (p != null) player = p.transform;
        timer = interval;
    }

    void Update()
    {
        if (player == null || projectilePrefab == null) return;
        if (Mathf.Abs(player.position.x - transform.position.x) > activeDistance) return;

        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            Instantiate(projectilePrefab, transform.position, Quaternion.identity);
            timer = interval;
        }
    }
}
