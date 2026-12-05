using UnityEngine;

public class WheelModule : MonoBehaviour
{
    [Header("Wheel")]
    [SerializeField, Min(0f)]
    private float driveForce = 35f;

    [SerializeField]
    private Collider2D contactCollider;

    public float DriveForce => driveForce;

    private void Awake()
    {
        if (contactCollider == null)
        {
            contactCollider = GetComponent<Collider2D>();
        }
    }

    public bool IsGrounded(LayerMask groundLayers)
    {
        if (contactCollider == null)
            return false;

        return contactCollider.IsTouchingLayers(
            groundLayers.value
        );
    }
}