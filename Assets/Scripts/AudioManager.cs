using UnityEngine.Audio;
using UnityEngine;
using Unity.VisualScripting;

public class AudioManager : MonoBehaviour
{
    public Sound[] sounds;

    public float SoundEffectVolume;
    public float MusicVolume;

    
    public static AudioManager instance;


    void Awake()
    {
        DontDestroyOnLoad(gameObject);

        if (instance == null)
            instance = this;
        else
        {
            Destroy(gameObject);
            return;
        }

        foreach (Sound s in sounds)
        {
            s.source = gameObject.AddComponent<AudioSource>();
            s.source.clip = s.clip;
            s.source.loop = s.loop;
        }
    }


    // FindObjectOfType<AudioManager>().Play(name of sound)
    public void Play (string name)
    {
        int index = 0;

        
        foreach (Sound sound in sounds)
        {
            index++;
            if (sound.name == name)
            {
                sound.source.pitch = sound.pitch;
                if (sound.SoundEffect){
                    sound.source.volume = SoundEffectVolume;
                    sound.source.PlayOneShot(sound.source.clip);
                                        

                }
                else if (!sound.SoundEffect){
                    sound.source.volume = MusicVolume;
                    sound.source.Play();

                }

                
            }

        }
    }

    // FindObjectOfType<AudioManager>().StopSound(name of sound)
    public void StopSound(string name)
    {
        int index = 0;
        foreach (Sound sound in sounds)
        {
            index++;
            if (sound.name == name)
            {
                sound.source.Stop();
            }
        }
    }
    public void MuteSoundMusic()
    {
        foreach (Sound sound in sounds)
        {
            if (!sound.SoundEffect)
            {
                sound.source.mute = !sound.source.mute;
            }
        }
    }
    public void MuteSoundEffect()
    {
        foreach (Sound sound in sounds)
        {
            if (sound.SoundEffect)
            {
                sound.source.mute = !sound.source.mute;
            }
        }
    }
}