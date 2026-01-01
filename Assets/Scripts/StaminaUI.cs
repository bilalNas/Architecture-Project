using UnityEngine;
using UnityEngine.UI;

public class StaminaUI : MonoBehaviour
{
    [SerializeField] private StaminaSystem staminaSystem;
    [SerializeField] private Image staminaFillImage;

    void Update()
    {
        if (staminaSystem != null && staminaFillImage != null)
        {
            float fillAmount = staminaSystem.currentStamina / staminaSystem.maxStamina;
            staminaFillImage.fillAmount = fillAmount;
        }
    }
}
