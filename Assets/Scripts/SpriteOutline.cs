using UnityEngine;

// Draws a 1-pixel outline around a sprite using offset copies behind it.
// The copies are drawn with a flat-color material, so the outline is a clean
// solid color no matter what colors the original sprite has.
[RequireComponent(typeof(SpriteRenderer))]
public class SpriteOutline : MonoBehaviour
{
    public Material outlineMaterial;      // material using the Custom/SpriteSolidColor shader
    public float pixelsPerUnit = 32f;     // same as the sprite import setting
    public float thicknessInPixels = 1f;

    SpriteRenderer sr;
    SpriteRenderer[] copies;
    static readonly Vector2[] directions =
    {
        Vector2.up, Vector2.down, Vector2.left, Vector2.right,
        new Vector2(1, 1), new Vector2(-1, 1), new Vector2(1, -1), new Vector2(-1, -1)
    };

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();

        if (outlineMaterial == null)
        {
            Debug.LogWarning("SpriteOutline: assign an outline material. Outline disabled.");
            enabled = false;
            return;
        }

        copies = new SpriteRenderer[directions.Length];
        for (int i = 0; i < directions.Length; i++)
        {
            GameObject go = new GameObject("Outline_" + i);
            go.transform.SetParent(transform, false);
            SpriteRenderer c = go.AddComponent<SpriteRenderer>();
            c.sharedMaterial = outlineMaterial;
            copies[i] = c;
        }
    }

    void LateUpdate()
    {
        float offset = thicknessInPixels / pixelsPerUnit;
        Vector3 scale = transform.lossyScale;

        for (int i = 0; i < copies.Length; i++)
        {
            SpriteRenderer c = copies[i];
            c.sprite = sr.sprite;
            c.flipX = sr.flipX;
            c.flipY = sr.flipY;
            c.enabled = sr.enabled;
            c.sortingLayerID = sr.sortingLayerID;
            c.sortingOrder = sr.sortingOrder - 1;
            c.transform.localPosition = new Vector3(
                directions[i].x * offset / Mathf.Abs(scale.x),
                directions[i].y * offset / Mathf.Abs(scale.y), 0f);
        }
    }
}
