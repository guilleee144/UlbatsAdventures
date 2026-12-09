using System.Collections;
using UnityEngine;

// Leaves fading ghost copies of the sprite while the player dashes.
[RequireComponent(typeof(PlayerController), typeof(SpriteRenderer))]
public class DashTrail : MonoBehaviour
{
    public float spawnInterval = 0.03f;   // time between ghost copies
    public float fadeTime = 0.25f;        // time a ghost takes to fade out
    public Color ghostColor = new Color(0.4f, 0.8f, 1f, 0.6f);

    PlayerController player;
    SpriteRenderer sr;
    float timer;

    void Awake()
    {
        player = GetComponent<PlayerController>();
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (!player.IsDashing) { timer = 0f; return; }

        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            SpawnGhost();
            timer = spawnInterval;
        }
    }

    void SpawnGhost()
    {
        GameObject g = new GameObject("DashGhost");
        g.transform.SetPositionAndRotation(transform.position, transform.rotation);
        g.transform.localScale = transform.localScale;

        SpriteRenderer gsr = g.AddComponent<SpriteRenderer>();
        gsr.sprite = sr.sprite;
        gsr.flipX = sr.flipX;
        gsr.sortingLayerID = sr.sortingLayerID;
        gsr.sortingOrder = sr.sortingOrder - 1;
        gsr.color = ghostColor;

        StartCoroutine(Fade(gsr, g));
    }

    IEnumerator Fade(SpriteRenderer gsr, GameObject g)
    {
        float t = 0f;
        Color start = gsr.color;
        while (t < fadeTime)
        {
            t += Time.deltaTime;
            Color c = start;
            c.a = Mathf.Lerp(start.a, 0f, t / fadeTime);
            gsr.color = c;
            yield return null;
        }
        Destroy(g);
    }
}
