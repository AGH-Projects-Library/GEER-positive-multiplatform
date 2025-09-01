using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class EnjoymentMusicManager : MonoBehaviour
{
    public static EnjoymentMusicManager Instance { get; private set; }

    private AudioSource audioSource;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            audioSource = GetComponent<AudioSource>();
            audioSource.loop = true;
            audioSource.playOnAwake = false;

            if (audioSource.clip != null)
                audioSource.Play();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void PauseMusic()
    {
        if (audioSource.isPlaying)
        {
            audioSource.Pause();
            Debug.Log("Music paused.");
        }
    }

    public void ResumeMusic()
    {
        if (!audioSource.isPlaying)
        {
            audioSource.UnPause(); 
            Debug.Log("Music resumed.");
        }
    }
}