using UnityEngine;
using UnityEngine.UI;

public class HealthSliderIndicator : MonoBehaviour
{
    [SerializeField] private Health _health;
    [SerializeField] private Slider _slider;

    private void OnEnable()
    {
        _health.HealthChanged += OnValueChanged;

        OnValueChanged(_health.CurrentValue, _health.MaxValue);
    }

    private void OnDisable()
    {
        _health.HealthChanged -= OnValueChanged;
    }

    private void OnValueChanged(float currentValue, float maxValue)
    {
        _slider.value = currentValue / maxValue;
    }
}