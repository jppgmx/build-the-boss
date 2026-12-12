
using UnityEngine;

public class ProjectileWeapon : WeaponBase
{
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

    public override void TryFire()
    {
        if (projectilePrefab == null ||
            muzzle == null ||
            Owner == null)
            return;

        if (Owner.IsDead || Time.timeScale == 0f)
            return;

        if (Time.time < nextShotTime)
            return;

        nextShotTime =
            Time.time + 1f / fireRate;
        if (audioSource != null && audioClip != null)
            audioSource.PlayOneShot(audioClip, 1);

        BulletProjectile projectile = Instantiate(
            projectilePrefab,
            muzzle.position,
            muzzle.rotation
        );

        projectile.Initialize(
            Owner,
            muzzle.right,
            projectileSpeed,
            damage
        );
    }
}
