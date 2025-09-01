using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance { get; private set; }

    [Header("Music settings")]
    [Tooltip("Efekt odgrywany przy zatrzymaniu muzyki (np. krótki 'stinger').")]
    public AudioClip EndSfx;

    private AudioSource _source;

    private void Awake()
    {
        // singleton
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        _source = GetComponent<AudioSource>();
        _source.loop = true;
        _source.playOnAwake = true;
    }

    public void PlayMusic(AudioClip clip, float volume = 1f)
    {
        if (clip == null) return;
        _source.clip = clip;
        _source.volume = Mathf.Clamp01(volume);
        _source.Play();
    }

    public void StopMusic(bool playEndSfx = true)
    {
        _source.Stop();

        if (playEndSfx && EndSfx != null && SFXManager.Instance != null)
        {
            SFXManager.Instance.PlaySFX(EndSfx);
        }
    }

    public void ResumeMusic()
    {
        if (!_source.isPlaying && _source.clip != null)
            _source.Play();
    }
}