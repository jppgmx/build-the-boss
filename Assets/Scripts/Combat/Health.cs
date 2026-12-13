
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
    public event Action<Health, float> Damaged;
    public event Action<Health> Died;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip audioClip;
    [SerializeField, Min(0f)] private float minHitSoundInterval = 0.08f;

    private float lastHitSoundTime = float.NegativeInfinity;

    private void Awake()
    {
        if (audioSource == null)
            TryGetComponent(out audioSource);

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

        float previousHealth = CurrentHealth;

        CurrentHealth = Mathf.Max(
            0f,
            CurrentHealth - amount
        );

        float actualDamage = previousHealth - CurrentHealth;

        if (actualDamage <= 0f)
            return;

        if (audioSource != null &&
            audioClip != null &&
            Time.time - lastHitSoundTime >= minHitSoundInterval)
        {
            lastHitSoundTime = Time.time;
            audioSource.PlayOneShot(audioClip, 1f);
        }

        // Evento específico de dano.
        Damaged?.Invoke(this, actualDamage);

        // Evento geral de mudança de vida.
        Changed?.Invoke(this);

        if (IsDead)
            Died?.Invoke(this);
    }

}
