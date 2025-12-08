using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;
    public static AudioManager Instance { get; private set; }

    private void Awake()
    {
        Instance = this;
    }

    public void PlayAudio(AudioClip audioClip, float volum = 1.0f)
    {
        audioSource.PlayOneShot(audioClip, volum);
    }
}
