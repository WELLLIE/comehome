using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManger : MonoBehaviour
{
    public AudioSource audioSource;

    private void Start()
    {
        audioSource.Play();
        audioSource.volume = 0.5f;
        audioSource.pitch = 1.0f;
    }

    public void PlayAudio()
    {
        audioSource.Play();
    }

    public void StopAudio()
    {
        audioSource.Stop();
    }

    public void PuseAudio()
    {
        audioSource.Pause();
    }

    public void SetVolume(float volume)
    {
        audioSource.volume = volume;
    }
}
