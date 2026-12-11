using UnityEngine;

public class WheelModule : MonoBehaviour
{
    private const int MaxContacts = 8;

    [Header("Wheel")]
    [SerializeField, Min(0f)]
    private float driveForce = 25f;

    [SerializeField]
    private Collider2D contactCollider;

    [SerializeField, Range(0f, 1f)]
    private float minGroundNormalY = 0.5f;

    [Header("Visual Spin")]
    [SerializeField]
    private Transform wheelVisual;

    [SerializeField, Min(0.05f)]
    private float visualRadius = 0.5f;

    [SerializeField, Min(0f)]
    private float airSpinSpeed = 420f;

    [SerializeField, Min(0f)]
    private float airSpinDamping = 600f;

    private readonly ContactPoint2D[] contacts = new ContactPoint2D[MaxContacts];
    private ContactFilter2D groundContactFilter;
    private float currentAngularSpeed;

    public float DriveForce => driveForce;
    public bool IsGroundedNow { get; private set; }

    private void Awake()
    {
        if (contactCollider == null)
        {
            contactCollider = GetComponent<Collider2D>();
        }

        if (wheelVisual == null)
        {
            SpriteRenderer[] renderers = GetComponentsInChildren<SpriteRenderer>();
            foreach (SpriteRenderer spriteRenderer in renderers)
            {
                if (spriteRenderer.transform != transform)
                {
                    wheelVisual = spriteRenderer.transform;
                    break;
                }
            }
        }

        groundContactFilter = new ContactFilter2D
        {
            useLayerMask = true,
            useTriggers = false
        };
    }

    public bool IsGrounded(LayerMask groundLayers)
    {
        if (contactCollider == null || !contactCollider.enabled)
        {
            IsGroundedNow = false;
            return false;
        }

        groundContactFilter.layerMask = groundLayers;
        int contactCount = contactCollider.GetContacts(groundContactFilter, contacts);
        Vector2 center = contactCollider.bounds.center;

        for (int i = 0; i < contactCount; i++)
        {
            Vector2 toCenter = center - contacts[i].point;
            if (toCenter.sqrMagnitude <= 0.0001f)
                continue;

            if (toCenter.normalized.y >= minGroundNormalY)
            {
                IsGroundedNow = true;
                return true;
            }
        }

        IsGroundedNow = false;
        return false;
    }

    public void UpdateVisualSpin(float linearVelocityX, float moveInput, float deltaTime)
    {
        if (wheelVisual == null || deltaTime <= 0f)
            return;

        if (IsGroundedNow)
        {
            float baseRadius = contactCollider is CircleCollider2D circle && circle.radius > 0.05f
                ? circle.radius
                : visualRadius;

            float scale = Mathf.Abs(transform.lossyScale.x);
            float effectiveRadius = Mathf.Max(0.05f, baseRadius * (scale > 0.01f ? scale : 1f));
            currentAngularSpeed = -(linearVelocityX / effectiveRadius) * Mathf.Rad2Deg;
        }
        else if (!Mathf.Approximately(moveInput, 0f))
        {
            float targetAirSpeed = -moveInput * airSpinSpeed;
            currentAngularSpeed = Mathf.MoveTowards(
                currentAngularSpeed,
                targetAirSpeed,
                airSpinDamping * deltaTime
            );
        }
        else
        {
            currentAngularSpeed = Mathf.MoveTowards(
                currentAngularSpeed,
                0f,
                airSpinDamping * deltaTime
            );
        }

        wheelVisual.Rotate(0f, 0f, currentAngularSpeed * deltaTime, Space.Self);
    }
}