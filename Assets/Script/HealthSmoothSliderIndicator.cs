using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class HealthSmoothSliderIndicator : MonoBehaviour
{
    [SerializeField] private Health _health;
    [SerializeField] private Slider _slider;
    [SerializeField] private float _fillSpeed;

    private Coroutine _fillCoroutine;

    private void OnEnable()
    {
        _health.HealthChanged += OnHealthChanged;
    }

    private void OnDisable()
    {
        _health.HealthChanged -= OnHealthChanged;
    }

    private void OnHealthChanged(float currentHealth, float maxHealth)
    {
        float targetValue = currentHealth / maxHealth;

        if (_fillCoroutine != null)
        {
            StopCoroutine(_fillCoroutine);
        }

        _fillCoroutine = StartCoroutine(ChangeFillAmount(targetValue));
    }

    private IEnumerator ChangeFillAmount(float targetValue)
    {
        while (!Mathf.Approximately(_slider.value, targetValue))
        {
            _slider.value = Mathf.MoveTowards(_slider.value, targetValue, _fillSpeed * Time.deltaTime);
            yield return null;
        }
    }
}