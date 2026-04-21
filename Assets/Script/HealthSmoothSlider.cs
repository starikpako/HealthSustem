using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class HealthSmoothSlider : HealthBar
{
    [SerializeField] private Slider _slider;
    [SerializeField] private float _speed = 2f;
    private Coroutine _currentCoroutine;

    protected override void OnValueChanged(float current, float max)
    {
        if (_currentCoroutine != null) StopCoroutine(_currentCoroutine);
        _currentCoroutine = StartCoroutine(SmoothUpdate(current / max));
    }

    private IEnumerator SmoothUpdate(float targetValue)
    {
        while (!Mathf.Approximately(_slider.value, targetValue))
        {
            _slider.value = Mathf.MoveTowards(_slider.value, targetValue, _speed * Time.deltaTime);
            yield return null;
        }
    }
}