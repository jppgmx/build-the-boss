
using UnityEngine;

public class LaserWeapon : WeaponBase
{
    [Header("Visual")]
    [SerializeField] private LineRenderer beam;
    [SerializeField] private ParticleSystem endEffect;

    [Header("Laser")]
    [SerializeField, Min(0.1f)]
    private float maxRange = 6f;

    [SerializeField, Min(0f)]
    private float damagePerSecond = 20f;

    [Header("Collision")]
    [SerializeField]
    private LayerMask collisionMask;

    private void Awake()
    {
        if (endEffect == null)
            endEffect = GetComponentInChildren<ParticleSystem>();

        if (endEffect != null)
        {
            endEffect.Stop(
                true,
                ParticleSystemStopBehavior.StopEmittingAndClear
            );
        }

        if (beam == null)
            return;

        beam.positionCount = 2;
        beam.useWorldSpace = true;

        // Espessura uniforme do feixe.
        beam.widthMultiplier = 0.08f;

        // Inicialmente invisível.
        beam.enabled = false;
    }


    public override void TryFire()
    {
        if (beam == null || muzzle == null)
        {
            Stop();
            return;
        }

        if (Owner == null ||
            Owner.IsDead ||
            Time.timeScale == 0f)
        {
            Stop();
            return;
        }

        if (audioSource != null && audioClip != null && !audioSource.isPlaying)
        {
            audioSource.clip = audioClip;
            audioSource.loop = true;
            audioSource.Play();
        }

        Vector2 origin = muzzle.position;
        Vector2 direction = ((Vector2)muzzle.right).normalized;

        // Alcance máximo quando não existe obstáculo.
        Vector2 endPoint = origin + direction * maxRange;

        // Máscara de colisão configurada no Inspector.
        int mask = collisionMask.value;

        // Garante que o herói seja considerado pelo raycast.
        int heroLayer = LayerMask.NameToLayer("Hero");

        if (heroLayer >= 0)
        {
            mask |= 1 << heroLayer;
        }

        // Identifica a Layer das plataformas.
        int platformLayer = LayerMask.NameToLayer("Platform");

        // Ignora plataformas se o laser estiver
        // apontando para cima ou horizontalmente.
        if (platformLayer >= 0 && direction.y >= -0.01f)
        {
            mask &= ~(1 << platformLayer);
        }

        // O Raycast encontra o primeiro obstáculo
        // permitido pela máscara dinâmica.
        RaycastHit2D hit = Physics2D.Raycast(
            origin,
            direction,
            maxRange,
            mask
        );

        if (hit.collider != null)
        {
            // Interrompe o feixe no primeiro impacto.
            endPoint = hit.point;

            // Verifica se o objeto atingido possui vida.
            Health target =
                hit.collider.GetComponentInParent<Health>();

            // Aplica dano somente a um alvo diferente
            // do proprietário do laser.
            if (target != null && target != Owner)
            {
                target.TakeDamage(
                    damagePerSecond * Time.deltaTime
                );
            }
        }

        Vector3 endWorldPosition = new Vector3(
            endPoint.x,
            endPoint.y,
            muzzle.position.z
        );

        // Atualiza a representação visual.
        beam.enabled = true;

        beam.SetPosition(
            0,
            new Vector3(
                origin.x,
                origin.y,
                muzzle.position.z
            )
        );

        beam.SetPosition(1, endWorldPosition);

        if (endEffect != null)
        {
            endEffect.transform.position = endWorldPosition;

            if (!endEffect.isEmitting)
                endEffect.Play();
        }
    }


    public void Stop()
    {
        if (beam != null)
            beam.enabled = false;

        if (endEffect != null && endEffect.isEmitting)
        {
            endEffect.Stop(
                true,
                ParticleSystemStopBehavior.StopEmitting
            );
        }

        if (audioSource != null && audioSource.isPlaying)
            audioSource.Stop();
    }

    private void OnDisable()
    {
        Stop();
    }
}
