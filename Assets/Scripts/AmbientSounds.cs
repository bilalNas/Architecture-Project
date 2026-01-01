using UnityEngine;
using System.Collections;

public class AmbientSounds : MonoBehaviour
{
    public string[] explosionClipNames = { "explosion_1", "explosion_2" };
    public string[] gunfireClipNames = { "gunfire_1", "gunfire_2", "gunfire_3" };
    public string[] cryingClipNames = { "cry_1", "cry_2", "cry_3", "cry_4", "cry_5" };

    public Vector2 mapBoundsMin;
    public Vector2 mapBoundsMax;

    public float minInterval = 1f;
    public float maxInterval = 5f;
    public float cryingMinInterval = 20f;
    public float cryingMaxInterval = 40f;

    public float cryingVolume = 0.4f; // Volume multiplier for crying sounds

    void Start()
    {
        StartCoroutine(PlayRandomCombatSounds());
        StartCoroutine(PlayRandomCryingSounds());
    }

    IEnumerator PlayRandomCombatSounds()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(minInterval, maxInterval));

            int instances = Random.Range(1, 4); // 1 to 3 instances
            for (int i = 0; i < instances; i++)
            {
                bool isExplosion = Random.value > 0.5f;
                string[] clipArray = isExplosion ? explosionClipNames : gunfireClipNames;
                string clipName = clipArray[Random.Range(0, clipArray.Length)];

                Vector3 soundPosition = GetRandomPosition();
                Play3DSound(clipName, soundPosition);
            }
        }
    }

    IEnumerator PlayRandomCryingSounds()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(cryingMinInterval, cryingMaxInterval));

            int instances = Random.Range(1, 4); // 1 to 3 instances
            for (int i = 0; i < instances; i++)
            {
                if (cryingClipNames.Length == 0) continue;

                string clipName = cryingClipNames[Random.Range(0, cryingClipNames.Length)];
                Vector3 soundPosition = GetRandomPosition();

                Play3DSound(clipName, soundPosition, cryingVolume);
            }
        }
    }

    Vector3 GetRandomPosition()
    {
        float x = Random.Range(mapBoundsMin.x, mapBoundsMax.x);
        float z = Random.Range(mapBoundsMin.y, mapBoundsMax.y);
        return new Vector3(x, 1.5f, z);
    }

    void Play3DSound(string clipName, Vector3 position, float customVolume = 1f)
    {
        AudioClip clip = null;

        foreach (var c in SoundManager.instance.soundClips)
        {
            if (c.name == clipName)
            {
                clip = c;
                break;
            }
        }

        if (clip == null)
        {
            Debug.LogWarning("Clip not found: " + clipName);
            return;
        }

        if (clipName.ToLower().Contains("gunfire"))
        {
            StartCoroutine(PlayGunfireBurst(clip, position, Random.Range(7, 9)));
        }
        else
        {
            GameObject tempGO = new GameObject("TempSound_" + clipName);
            tempGO.transform.position = position;

            AudioSource audioSource = tempGO.AddComponent<AudioSource>();
            audioSource.clip = clip;
            audioSource.spatialBlend = 1.0f;
            audioSource.volume = customVolume;
            audioSource.minDistance = 5f;
            audioSource.maxDistance = 50f;
            audioSource.Play();

            Destroy(tempGO, clip.length + 1f);
        }
    }

    IEnumerator PlayGunfireBurst(AudioClip clip, Vector3 position, int shots = 7)
    {
        for (int i = 0; i < shots; i++)
        {
            GameObject tempGO = new GameObject("TempGunfire");
            tempGO.transform.position = position;

            AudioSource audioSource = tempGO.AddComponent<AudioSource>();
            audioSource.clip = clip;
            audioSource.spatialBlend = 1.0f;
            audioSource.volume = 1f;
            audioSource.minDistance = 5f;
            audioSource.maxDistance = 50f;
            audioSource.Play();

            Destroy(tempGO, clip.length + 0.5f);
            yield return new WaitForSeconds(Random.Range(0.1f, 0.25f));
        }
    }
}