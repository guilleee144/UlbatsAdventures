using UnityEngine;

// Plays a 2D sound effect (it sounds the same wherever the camera is),
// even if the object that triggers it is destroyed or the scene changes.
public static class SFX
{
    public static void Play(AudioClip clip, float volume = 1f)
    {
        if (clip == null) return;

        GameObject go = new GameObject("SFX_" + clip.name);
        AudioSource src = go.AddComponent<AudioSource>();
        src.clip = clip;
        src.volume = volume;
        src.spatialBlend = 0f;      // 2D: does not depend on position
        src.playOnAwake = false;
        src.Play();

        Object.DontDestroyOnLoad(go);
        Object.Destroy(go, clip.length + 0.2f);
    }
}
