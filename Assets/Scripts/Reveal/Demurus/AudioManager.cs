using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

[Serializable]

public class SoundClass
{
    public string name;
    public AudioClip clip;
    [Range(0F, 1F)]
    public float volume = 1;

    [Range(-2F, 2F)] public float pitch = 1;

    //[HideInInspector]
    //public AudioSource source;

    public bool loop;
    public AudioMixerGroup audioMixerGroup;
}

[RequireComponent(typeof(AudioSource))]

public class AudioManager : MonoBehaviour
{
    public SoundClass[] sounds;
    public AudioSource audioSource;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        //foreach (SoundClass s in sounds)
        //{
        //    s.source = gameObject.AddComponent<AudioSource>();
        //    s.source.clip = s.clip;
        //    s.source.volume = s.volume;
        //    s.source.loop = s.loop;
        //    s.source.outputAudioMixerGroup = s.audioMixerGroup;
        //}



    }

    public void Play(string name)
    {
        if (PlayerPrefs.GetInt("Sound") == 1)
        {
            SoundClass s = Array.Find(sounds, sound => sound.name == name);
            audioSource.clip = s.clip;
            audioSource.volume = s.volume;
            audioSource.loop = s.loop;
            audioSource.pitch = s.pitch;
            audioSource.Play();
        }       

        if (PlayerPrefs.GetInt("Music") == 1)
        {
            
        }
        
        /*SoundClass s = Array.Find(sounds, sound => sound.name == name);
        audioSource.clip = s.clip;
        audioSource.volume = s.volume;
        audioSource.loop = s.loop;
        audioSource.pitch = s.pitch;
        audioSource.Play();*/
    }

    public void Stop(string name)
    {
        SoundClass s = Array.Find(sounds, sound => sound.name == name);
        audioSource.clip = s.clip;
    }

    public void PlayOnce(AudioClip name)
    {
        SoundClass s = Array.Find(sounds, sound => sound.clip == name);
        audioSource.clip = s.clip;
    }
}
