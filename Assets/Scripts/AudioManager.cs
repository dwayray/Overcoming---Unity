using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [SerializeField] private AudioSource backgroundAudioSound;
    [SerializeField] private AudioSource effectAudioSound;
    [SerializeField] private AudioClip backGroundClip;
    [SerializeField] private AudioClip JumpClip;
    [SerializeField] private AudioClip coinClip;

    void Start()
    {
        PlayBackGroundMusic();
    }


    public void PlayBackGroundMusic()
    {
        backgroundAudioSound.clip = backGroundClip;
        backgroundAudioSound.Play();
    }
    public void PlayCoinSound()
    {
        effectAudioSound.PlayOneShot(coinClip);
    }
    public void PlayJumpSound()
    {
        effectAudioSound.PlayOneShot(JumpClip);
    }
}
