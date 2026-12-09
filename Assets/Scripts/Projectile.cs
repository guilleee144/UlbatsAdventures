using UnityEngine;

// Projectile that moves in a straight line (to the left by default).
// It stays still until the player gets close, then it starts moving
// and is destroyed after "lifeTime" seconds.
public class Projectile : MonoBehaviour
{
    public float speed = 4f;
    public Vector2 direction = Vector2.left;
    public float lifeTime = 8f;
    public float activateDistance = 14f;   // distance to the player that activates it

    Transform player;
    bool active;

    void Start()
    {
        var p = FindFirstObjectByType<PlayerController>();
        if (p != null) player = p.transform;
    }

    void Update()
    {
        if (!active)
        {
            if (player == null) return;
            if (Mathf.Abs(transform.position.x - player.position.x) <= activateDistance)
            {
                active = true;
                Destroy(gameObject, lifeTime);
            }
            return;
        }

        transform.Translate(direction.normalized * speed * Time.deltaTime, Space.World);
    }
}
