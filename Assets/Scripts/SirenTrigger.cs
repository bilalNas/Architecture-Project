using UnityEngine;
using System.Collections;
using UnityEngine.Rendering;

public class SirenTrigger : MonoBehaviour
{
    public string sirenClipName = "Siren";
    public float delayBeforeStart = 5f;
    public float sirenDuration = 30f;
    public float fadeDuration = 3f;
    public float maxVolume = 0.6f;

    private AudioSource sirenSource;

    void Start()
    {
        // Start siren after a delay
        Invoke(nameof(StartSiren), delayBeforeStart);
    }

    void StartSiren()
    {
        // Create a new audio source for the siren
        sirenSource = gameObject.AddComponent<AudioSource>();
        AudioClip sirenClip = null;

        // Look for siren clip in the SoundManager list
        foreach (var clip in SoundManager.instance.soundClips)
        {
            if (clip.name == sirenClipName)
            {
                sirenClip = clip;
                break;
            }
        }

        sirenSource.clip = sirenClip;
        sirenSource.volume = 0f; // starts at zero
        sirenSource.Play();

        StartCoroutine(FadeIn(sirenSource, fadeDuration));
        Invoke(nameof(FadeOutAndStop), sirenDuration);
    }

    void FadeOutAndStop()
    {
        StartCoroutine(FadeOut(sirenSource, fadeDuration));
    }

    IEnumerator FadeIn(AudioSource audioSource, float duration)
    {
        float currentTime = 0f;
        while (currentTime < duration)
        {
            currentTime += Time.deltaTime;
            audioSource.volume = Mathf.Clamp01(currentTime / duration) * maxVolume;
            yield return null;
        }
    }

    IEnumerator FadeOut(AudioSource audioSource, float duration)
    {
        float startVolume = audioSource.volume;
        float currentTime = 0f;

        while (currentTime < duration)
        {
            currentTime += Time.deltaTime;
            audioSource.volume = Mathf.Lerp(startVolume, 0f, currentTime / duration);
            yield return null;
        }

        audioSource.Stop();
        Destroy(audioSource);
    }
}
