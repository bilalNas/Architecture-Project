using UnityEngine;

public class StaminaSystem : MonoBehaviour
{
     [Header("Stamina Settings")]
    public float maxStamina = 1000000f;
    public float currentStamina;

    public float walkDrainRate = 0.00002f;
    public float runDrainRate = 0.0001f;
    public float regenRate = 10f;

    public float replenishRate = 30f;

    public bool isDepleting = false;

    private void Start()
    {
        currentStamina = maxStamina;
    }

    void Update()
    {
        HandleStamina();
    }

    private void HandleStamina()
    {
        if (isDepleting)
            return; // controlled by PlayerMovement manually

        // Optional: Passive regeneration if idle
        // currentStamina += regenRate * Time.deltaTime;
        // currentStamina = Mathf.Clamp(currentStamina, 0, maxStamina);
    }

    public void Drain(float rate)
    {
        currentStamina -= rate * Time.deltaTime;
        currentStamina = Mathf.Clamp(currentStamina, 0, maxStamina);
    }

    public void Replenish()
    {
        currentStamina = Mathf.Clamp(currentStamina + replenishRate, 0, maxStamina);
        Debug.Log("Stamina replenished: " + currentStamina);
    }

    public bool IsExhausted()
    {
        return currentStamina <= 0f;
    }
}
