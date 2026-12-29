
using UnityEngine;
using UnityEngine.UI;

public class HealthBarUI : MonoBehaviour
{
    public Health health;
    public Slider healthSlider;

    void Start()
    {
        healthSlider.minValue = 0;
        healthSlider.maxValue = health.maxHealth;
        healthSlider.value = health.Current;
    }

    void Update()
    {
        healthSlider.value = health.Current;
    }
}
