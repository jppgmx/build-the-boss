
using System;

using UnityEngine;

public class Health : MonoBehaviour, IDamageable
{
    [SerializeField, Min(1f)]
    private float initialMaxHealth = 100f;

    public float MaxHealth { get; private set; }
    public float CurrentHealth { get; private set; }

    public bool IsDead => CurrentHealth <= 0f;

    public event Action<Health> Changed;
    public event Action<Health> Died;

    private void Awake()
    {
        SetMaxHealth(initialMaxHealth);
    }

    public void SetMaxHealth(float value)
    {
        MaxHealth = Mathf.Max(1f, value);
        CurrentHealth = MaxHealth;

        Changed?.Invoke(this);
    }

    public void TakeDamage(float amount)
    {
        if (amount <= 0f || IsDead)
            return;

        CurrentHealth = Mathf.Max(
            0f,
            CurrentHealth - amount
        );

        Changed?.Invoke(this);

        if (IsDead)
            Died?.Invoke(this);
    }
}
