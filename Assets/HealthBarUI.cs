using UnityEngine;
using UnityEngine.UI;

public class HealthBarUI : MonoBehaviour
{
    [SerializeField] PlayerHealthSO healthSO;
    Slider slider;

    private void Awake()
    {
        slider = GetComponent<Slider>();

        healthSO.ResetHealth();

        slider.maxValue = healthSO.maxHealth;
        slider.value = healthSO.currentHealth;

        healthSO.OnHealthChanged += UpdateUI;



    }

    void UpdateUI(int current, int max)
    {
        slider.maxValue = max;
        slider.value = current;
    }

    private void OnDestroy()
    {
        healthSO.OnHealthChanged -= UpdateUI;
    }

}
