using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager instance;

    public AudioSource sfxSource;
    public AudioSource musicSource;

    public AudioClip backgroundMusic;
    [Range(0f, 1f)] public float musicVolume = 0.5f;

    public AudioClip[] soundClips;

    void Awake()
    {
            if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);

            if (backgroundMusic != null && musicSource != null)
            {
                musicSource.clip = backgroundMusic;
                musicSource.loop = true;
                musicSource.volume = musicVolume;
                musicSource.Play();
            }
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void PlaySound(AudioClip clip)
    {
        sfxSource.PlayOneShot(clip);
    }

    public void PlaySoundByName(string clipName)
    {
        foreach (var clip in soundClips)
        {
            if (clip.name == clipName)
            {
                PlaySound(clip);
                return;
            }
        }
        Debug.LogWarning("Sound not found: " + clipName);
    }

    public void ToggleMusic(bool state)
    {
        musicSource.mute = !state;
    }
}
