
using UnityEngine;

public class HealthBarHitFeedback : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Health health;
    [SerializeField] private CanvasGroup hitFlash;

    [Header("Flash")]
    [SerializeField, Range(0f, 1f)]
    private float flashOpacity = 0.7f;

    [SerializeField, Min(0.1f)]
    private float fadeSpeed = 4f;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip hitSound;

    [Header("Audio Timing")]
    [SerializeField, Min(0f)]
    private float minHitSoundInterval = 0.15f;

    private float nextHitSoundTime;

    private void Awake()
    {
        if (hitFlash != null)
            hitFlash.alpha = 0f;
    }

    private void OnEnable()
    {
        if (health != null)
            health.Damaged += OnDamaged;
    }

    private void OnDisable()
    {
        if (health != null)
            health.Damaged -= OnDamaged;
    }

    private void Update()
    {
        if (hitFlash == null)
            return;

        hitFlash.alpha = Mathf.MoveTowards(
            hitFlash.alpha,
            0f,
            fadeSpeed * Time.unscaledDeltaTime
        );
    }

    private void OnDamaged(Health source, float damage)
    {
        if (hitFlash != null)
            hitFlash.alpha = flashOpacity;

        if (audioSource != null && hitSound != null &&
            Time.unscaledTime >= nextHitSoundTime)
        {
            audioSource.PlayOneShot(hitSound);
            nextHitSoundTime = Time.unscaledTime + minHitSoundInterval;
        }
    }
}
