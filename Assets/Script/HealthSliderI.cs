using UnityEngine;
using UnityEngine.UI;

public class HealthSlider : HealthBar
{
    [SerializeField] private Slider _slider;

    protected override void OnValueChanged(float current, float max)
    {
        _slider.value = current / max;
    }
}