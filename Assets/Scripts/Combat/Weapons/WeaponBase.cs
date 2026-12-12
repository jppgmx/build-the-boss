using UnityEngine;

public abstract class WeaponBase : MonoBehaviour
{
    [Header("Aiming")]
    [SerializeField]
    protected Transform aimingPivot;

    [SerializeField]
    protected Transform muzzle;

    private Health owner_;
    private bool searchedForOwner_;

    [SerializeField]
    protected AudioSource audioSource;

    [SerializeField]
    protected AudioClip audioClip;

    protected Health Owner
    {
        get
        {
            if (!searchedForOwner_)
            {
                owner_ = GetComponentInParent<Health>();
                searchedForOwner_ = true;
            }
            return owner_;
        }
    }

    public virtual void AimAt(Vector2 targetPosition)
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

    public abstract void TryFire();
}
