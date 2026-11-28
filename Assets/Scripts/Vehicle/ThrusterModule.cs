using UnityEngine;

public class ThrusterModule : MonoBehaviour
{
    [Header("Thruster")]
    [SerializeField, Min(0f)]
    private float thrustForce = 120f;

    public float ThrustForce => thrustForce;

    public Vector2 Direction =>
        transform.right;
}