using UnityEngine;

public class ThrusterModule : MonoBehaviour
{
    [Header("Thruster")]
    [SerializeField, Min(0f)]
    private float thrustForce = 120f;

    [Header("Effects")]
    [SerializeField]
    private ParticleSystem exhaustParticles;

    public float ThrustForce => thrustForce;

    public Vector2 Direction =>
        transform.right;

    private void Awake()
    {
        if (exhaustParticles == null)
        {
            exhaustParticles = GetComponentInChildren<ParticleSystem>();
        }
    }

    public void SetThrustVisual(bool active)
    {
        if (exhaustParticles == null)
            return;

        if (active)
        {
            if (!exhaustParticles.isEmitting)
                exhaustParticles.Play();
        }
        else if (exhaustParticles.isEmitting)
        {
            exhaustParticles.Stop(
                true,
                ParticleSystemStopBehavior.StopEmitting
            );
        }
    }
}