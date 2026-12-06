
using UnityEngine;

public class ProjectileWeapon : MonoBehaviour
{
    [Header("Aiming")]
    [SerializeField]
    private Transform aimingPivot;

    [SerializeField]
    private Transform muzzle;

    [Header("Projectile")]
    [SerializeField]
    private BulletProjectile projectilePrefab;

    [Header("Weapon attributes")]
    [SerializeField, Min(0.1f)]
    private float fireRate = 2f;

    [SerializeField, Min(0f)]
    private float damage = 25f;

    [SerializeField, Min(0.1f)]
    private float projectileSpeed = 15f;

    private float nextShotTime;

    public void AimAt(Vector2 targetPosition)
    {
        if (aimingPivot == null)
            return;

        Vector2 direction =
            targetPosition - (Vector2)aimingPivot.position;

        if (direction.sqrMagnitude < 0.0001f)
            return;

        float angle = Mathf.Atan2(
            direction.y,
            direction.x
        ) * Mathf.Rad2Deg;

        aimingPivot.rotation =
            Quaternion.Euler(0f, 0f, angle);
    }

    public void TryFire(Health owner)
    {
        if (projectilePrefab == null ||
            muzzle == null ||
            owner == null)
            return;

        if (owner.IsDead || Time.timeScale == 0f)
            return;

        if (Time.time < nextShotTime)
            return;

        nextShotTime =
            Time.time + 1f / fireRate;

        BulletProjectile projectile = Instantiate(
            projectilePrefab,
            muzzle.position,
            muzzle.rotation
        );

        projectile.Initialize(
            owner,
            muzzle.right,
            projectileSpeed,
            damage
        );
    }
}
