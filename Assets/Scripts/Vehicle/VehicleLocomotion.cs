
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class VehicleLocomotion : MonoBehaviour
{
    [Header("Input")]
    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private InputActionReference thrustAction;

    [Header("Physics")]
    [SerializeField] private LayerMask groundLayers;
    [SerializeField, Min(0f)] private float maxWheelSpeed = 6f;

    private Rigidbody2D body;
    private WheelModule[] wheels;
    private ThrusterModule[] thrusters;

    private float moveInput;
    private bool thrustInput;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        // As peças já foram instanciadas pelo ArenaVehicleBuilder.
        wheels = GetComponentsInChildren<WheelModule>();
        thrusters = GetComponentsInChildren<ThrusterModule>();

        Debug.Log(
            $"Locomoção: {wheels.Length} rodas, " +
            $"{thrusters.Length} propulsores."
        );
    }

    private void OnEnable()
    {
        moveAction?.action?.Enable();
        thrustAction?.action?.Enable();
    }

    private void OnDisable()
    {
        moveAction?.action?.Disable();
        thrustAction?.action?.Disable();
    }

    private void Update()
    {
        moveInput = moveAction != null
            ? moveAction.action.ReadValue<float>()
            : 0f;

        thrustInput = thrustAction != null &&
            thrustAction.action.IsPressed();
    }

    private void FixedUpdate()
    {
        ApplyWheelForces();
        ApplyThrusterForces();
    }

    private void ApplyWheelForces()
    {
        if (Mathf.Approximately(moveInput, 0f))
            return;

        // Limita a aceleração na direção comandada.
        if (body.linearVelocity.x * moveInput >= maxWheelSpeed)
            return;

        foreach (WheelModule wheel in wheels)
        {
            if (!wheel.IsGrounded(groundLayers))
                continue;

            Vector2 force = Vector2.right *
                            (moveInput * wheel.DriveForce);

            body.AddForce(force, ForceMode2D.Force);
        }
    }

    private void ApplyThrusterForces()
    {
        if (!thrustInput)
            return;

        foreach (ThrusterModule thruster in thrusters)
        {
            Vector2 force =
                thruster.Direction * thruster.ThrustForce;

            body.AddForceAtPosition(
                force,
                thruster.transform.position,
                ForceMode2D.Force
            );
        }
    }
}
