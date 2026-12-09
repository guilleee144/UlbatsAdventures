using UnityEngine;

// The camera follows the player. It moves on X and smooths the height.
public class CameraFollow : MonoBehaviour
{
    public Transform target;          // drag the player here
    public float offsetX = 4f;        // the camera stays a bit ahead of the player
    public float smoothY = 5f;        // higher = follows faster vertically
    public float minY = 0f;           // the camera never goes below this height

    [Header("Horizontal limits (optional)")]
    public bool limitX = false;
    public float minX = 0f;           // the camera never goes further left than this
    public float maxX = 380f;         // nor further right (end of the level)

    void LateUpdate()
    {
        if (target == null) return;

        float x = target.position.x + offsetX;
        if (limitX) x = Mathf.Clamp(x, minX, maxX);

        float y = Mathf.Lerp(transform.position.y, Mathf.Max(target.position.y, minY), smoothY * Time.deltaTime);
        transform.position = new Vector3(x, y, transform.position.z);
    }
}
