using UnityEngine;

public abstract class HealthBar : MonoBehaviour
{
    [SerializeField] protected Health Health;

    private void OnEnable()
    {
        Health.Changed += OnValueChanged;
    }

    private void OnDisable()
    {
        Health.Changed -= OnValueChanged;
    }

    protected abstract void OnValueChanged(float current, float max);
}