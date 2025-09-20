using UnityEngine.Audio;
using System;
using UnityEngine;

public class audioManager : MonoBehaviour
{
    public Sound[] sounds;
    public AudioSource[] sources = new AudioSource[3];
    // Start is called before the first frame update
    void Awake()
    {
        foreach (Sound s in sounds)
        {

            AudioSource audio  = gameObject.AddComponent<AudioSource>();
            s.source = audio;
            s.source.clip = s.clip;
            s.source.pitch = s.pitch;
            s.source.volume = s.volume;
            s.source.loop = s.loop;
        }
    }

    void Start()
    {
        System.Random numberGenerator = new System.Random();
        int num = numberGenerator.Next(1, 4);
        if (num == 1)
        {
            Play("Theme");
        }
        else if (num == 2)
        {
            Play("Theme2");
        }
        else
        {
            Play("Theme3");
        }
    }

    // Update is called once per frame
    public void Play(string name)
    {
        if (name == "Defeat")
        {
            foreach (Sound s1 in sounds)
            {
                if (s1.name != "Defeat")
                {
                    s1.loop = false;
                }
            }
        }
        Sound s = Array.Find(sounds, sounds => sounds.name == name);
        if (s == null)
        {
            return;
        }
        s.source.Play();
    }
}
