using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class SFXManager : MonoBehaviour
{
    public static SFXManager Instance { get; private set; }

    private AudioSource _source;

    [Header("SFX Clips")]
    public AudioClip weaponPickupSFX;
    public AudioClip ammoPickupSFX;
    public AudioClip puzzleEndSFX;
    public AudioClip stepSFX;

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
        _source.loop = false;
        _source.playOnAwake = false;
    }

    public void PlaySFX(AudioClip clip, float volume = 1f)
    {
        if (clip == null) return;
        _source.PlayOneShot(clip, Mathf.Clamp01(volume));
    }


    public void PlayWeaponPickup() => PlaySFX(weaponPickupSFX);
    public void PlayAmmoPickup() => PlaySFX(ammoPickupSFX);
    public void PlayPuzzleEnd() => PlaySFX(puzzleEndSFX);
    public void PlayStep() => PlaySFX(stepSFX);
}