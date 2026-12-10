using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    private AudioSource audioS;

    private void Awake()
    {
        Instance = this;
        audioS = GetComponent<AudioSource>();
    }

    private void Start()
    {
        //PlayBgm(Config.bgmDay);
    }

    public void PlayBgm(string path)
    {
        AudioClip ac = Resources.Load<AudioClip>(path);

        audioS.clip = ac;
        audioS.Play();


    }

    public void PlayClip(string path,float volume =1)
    {
        AudioClip ac = Resources.Load<AudioClip>(path);
        AudioSource.PlayClipAtPoint(ac, Vector3.zero,volume);
    }



}
