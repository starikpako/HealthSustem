using UnityEngine;
using UnityEngine.UI;

public class HealthTester : MonoBehaviour
{
    [SerializeField] private Health _health;
    [SerializeField] private Button _damageButton;
    [SerializeField] private Button _healButton;  

    private void Awake()
    {
        _damageButton.onClick.AddListener(() => _health.TakeDamage(10));
        _healButton.onClick.AddListener(() => _health.Heal(10));
    }
}


