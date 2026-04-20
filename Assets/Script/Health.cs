using System;
using UnityEngine;
using UnityEngine.Events;

public class Health : MonoBehaviour
{
    [SerializeField] private float _maxValue = 100f;

    private float _currentValue;

    public event UnityAction<float, float> HealthChanged;

    public float MaxValue => _maxValue;
    public float CurrentValue => _currentValue;

    private void Awake()
    {
        _currentValue = _maxValue;
    }

    public void TakeDamage(float damage)
    {
        if (damage < 0) return;

        _currentValue = Mathf.Clamp(_currentValue - damage, 0, _maxValue);

        HealthChanged?.Invoke(_currentValue, _maxValue);
    }

    public void Heal(float amount)
    {
        if (amount < 0) return;

        _currentValue = Mathf.Clamp(_currentValue + amount, 0, _maxValue);

        HealthChanged?.Invoke(_currentValue, _maxValue);
    }
}