using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MusicChange : MonoBehaviour
{
    private int currentNumber;
    public AudioClip[] audioClips;
    public AudioSource audioSource;

    private void OnEnable()
    {
        EventHandler.MusicChange += OnMusicChange;
    }

    private void OnDisable()
    {
        EventHandler.MusicChange -= OnMusicChange;
    }

    private void OnMusicChange(int number)
    {
        if (currentNumber != number)
        {
            audioSource.clip = audioClips[number];
            audioSource.Play();
        }
        currentNumber = number;
    }
}
