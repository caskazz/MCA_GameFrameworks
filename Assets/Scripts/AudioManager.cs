using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [SerializeField] private AudioClip ambienceClip;
    [SerializeField] private float ambienceVolume = 0.4f;
    [SerializeField] private AudioClip musicClip;
    [SerializeField] private float musicVolume = 0.25f;

    [SerializeField] private AudioClip paintingLoopClip;
    [SerializeField] private AudioClip pickUpClip;
    [SerializeField] private AudioClip soldClip;
    [SerializeField] private float sfxVolume = 0.8f;
    [SerializeField] private float pitchVariation = 0.05f;

    private AudioSource paintingSource;
    private AudioSource sfxSource;

    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        CreateSource(ambienceClip, ambienceVolume, true);
        CreateSource(musicClip, musicVolume, true);
        paintingSource = CreateSource(paintingLoopClip, sfxVolume);
        sfxSource = CreateSource(null, sfxVolume);
    }

    // Creates a 2D audio source and optionally starts it right away.
    AudioSource CreateSource(AudioClip clip, float volume, bool play = false)
    {
        AudioSource source = gameObject.AddComponent<AudioSource>();
        source.clip = clip;
        source.volume = volume;
        source.loop = true;
        source.playOnAwake = false;
        source.spatialBlend = 0f;

        if (play && clip != null)
            source.Play();

        return source;
    }

    // Call every frame: the painting loop plays only while painting is true.
    public void SetPainting(bool painting)
    {
        if (paintingSource.clip == null || painting == paintingSource.isPlaying) return;

        if (painting) paintingSource.Play();
        else paintingSource.Stop();
    }

    public void PlayPickUp() => PlayEffect(pickUpClip);

    public void PlaySold() => PlayEffect(soldClip);

    void PlayEffect(AudioClip clip)
    {
        if (clip == null) return;

        sfxSource.pitch = 1f + Random.Range(-pitchVariation, pitchVariation);
        sfxSource.PlayOneShot(clip);
    }
}