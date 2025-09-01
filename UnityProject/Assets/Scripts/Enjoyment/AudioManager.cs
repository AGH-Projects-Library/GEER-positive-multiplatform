using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [SerializeField] AudioSource sfxSource;

    public AudioClip blasterSFX;
    public AudioClip applauseSFX;
    public AudioClip buttonClickSFX;
    public AudioClip incorrectSFX;
    public AudioClip correctSFX;

    public void PlaySFX(AudioClip clip)
    {
        sfxSource.PlayOneShot(clip);
    }
}
