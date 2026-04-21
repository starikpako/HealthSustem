using TMPro;
using UnityEngine;

public class HealthText : HealthBar
{
    [SerializeField] private TMP_Text _text;

    protected override void OnValueChanged(float current, float max)
    {
        _text.text = $"{current} / {max}";
    }
}