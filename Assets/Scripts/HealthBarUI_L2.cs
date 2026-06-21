// HealthBarUI_L2.cs
using UnityEngine;
using UnityEngine.UI;

public class HealthBarUI_L2 : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Health_L2 targetHealth;   // Drag your Player here
    [Header("UI")]
    [SerializeField] private Slider slider;            // Drag the Slider here
    [SerializeField] private Image fill;               // (Optional) the Fill image for color

    [Header("Colors (Optional)")]
    [SerializeField] private Gradient gradient;        // 0 = red, 1 = green

    void Awake()
    {
        if (!slider) slider = GetComponentInChildren<Slider>();
    }

    void Start()
    {
        if (!targetHealth || !slider) return;
        slider.minValue = 0;
        slider.maxValue = targetHealth.MaxHealth;
        slider.value = targetHealth.CurrentHealth;

        if (fill && gradient != null)
            fill.color = gradient.Evaluate(slider.normalizedValue);
    }

    void Update()
    {
        if (!targetHealth || !slider) return;
        // Poll the health each frame (simple + zero changes to Health_L2)
        slider.maxValue = targetHealth.MaxHealth;
        slider.value = targetHealth.CurrentHealth;

        if (fill && gradient != null)
            fill.color = gradient.Evaluate(slider.normalizedValue);
    }
}
