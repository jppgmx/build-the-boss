
using UnityEngine;

public class LaserWeapon : WeaponBase
{
    [Header("Visual")]
    [SerializeField] private LineRenderer beam;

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
            return;

        if (Owner == null ||
            Owner.IsDead ||
            Time.timeScale == 0f)
        {
            Stop();
            return;
        }

        Vector2 origin = muzzle.position;
        Vector2 direction = muzzle.right;

        // Ponto final quando não há obstáculos.
        Vector2 endPoint =
            origin + direction * maxRange;

        RaycastHit2D hit = Physics2D.Raycast(
            origin,
            direction,
            maxRange,
            collisionMask
        );

        if (hit.collider != null)
        {
            // Interrompe o feixe no primeiro impacto.
            endPoint = hit.point;

            Health target =
                hit.collider.GetComponentInParent<Health>();

            if (target != null && target != Owner)
            {
                target.TakeDamage(
                    damagePerSecond * Time.deltaTime
                );
            }
        }

        beam.enabled = true;

        beam.SetPosition(0, muzzle.position);
        beam.SetPosition(
            1,
            new Vector3(
                endPoint.x,
                endPoint.y,
                muzzle.position.z
            )
        );
    }

    public void Stop()
    {
        if (beam != null)
            beam.enabled = false;
    }

    private void OnDisable()
    {
        Stop();
    }
}
