using UnityEngine;

public class HealthTester : MonoBehaviour
{
    private const float DamageAmount = 10f;
    private const float HealAmount = 10f;

    [SerializeField] private Health _health;

    public void ApplyDamage()
    {
        _health.TakeDamage(DamageAmount);
    }

    public void ApplyHeal()
    {
        _health.Heal(HealAmount);
    }
}


      