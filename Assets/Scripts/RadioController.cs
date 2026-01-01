using UnityEngine;
using TMPro;

public class RadioController : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private Transform checkpoint;
    [SerializeField] private Light radioLight;
    [SerializeField] private AudioSource beepAudio;
    [SerializeField] private TextMeshProUGUI bunkerFoundText; // 👈 Add this

    
    [Header("Beep Settings")]
    [SerializeField] private float maxBeepInterval = 2f; // When far away
    [SerializeField] private float minBeepInterval = 0.2f; // When very close
    [SerializeField] private float detectionRange = 200f;

    private float currentBeepInterval;
    private float beepTimer;

    public bool foundBunker = false;
    public float bunkerDistance = 5.0f;

    void Update()
    {
        float distance = Vector3.Distance(player.position, checkpoint.position);

        if (distance > detectionRange)
        {
            return;
        }

        // Detect reaching the checkpoint
        if (!foundBunker && distance <= bunkerDistance)
        {
            foundBunker = true;
            Debug.Log("Bunker found!");
            if (bunkerFoundText != null)
                bunkerFoundText.gameObject.SetActive(true); // 👈 Enable the UI message
        }
        distance = Mathf.Clamp(distance, 0, detectionRange);
        
        currentBeepInterval = Mathf.Lerp(minBeepInterval, maxBeepInterval, distance / detectionRange);
        
        beepTimer += Time.deltaTime;
        if (beepTimer >= currentBeepInterval)
        {
            beepTimer = 0f;
            BeepAndBlink();
        }
    }

    private void BeepAndBlink()
    {
        if (beepAudio != null)
            beepAudio.Play();

        if (radioLight != null)
        {
            StartCoroutine(BlinkLight());
        }
    }

    private System.Collections.IEnumerator BlinkLight()
    {
        radioLight.enabled = true;
        yield return new WaitForSeconds(0.1f);
        radioLight.enabled = false;
    }
}
