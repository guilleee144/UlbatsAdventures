using UnityEngine;

// Looping background music. Put one in each scene.
// If the next scene uses the same song, it is not cut or restarted.
public class MusicPlayer : MonoBehaviour
{
    public AudioClip music;
    [Range(0f, 1f)] public float volume = 0.5f;

    static MusicPlayer current;

    void Awake()
    {
        if (current != null)
        {
            if (current.music == music)
            {
                Destroy(gameObject);
                return;
            }
            Destroy(current.gameObject);
        }

        current = this;
        DontDestroyOnLoad(gameObject);

        AudioSource src = gameObject.AddComponent<AudioSource>();
        src.clip = music;
        src.loop = true;
        src.volume = volume;
        src.playOnAwake = false;
        if (music != null) src.Play();
    }
}
