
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

    [Header("Braking")]
    [SerializeField, Min(0f)]
    private float brakeForcePerWheel = 75f;

    [SerializeField, Min(0f)]
    private float stopThreshold = 0.05f;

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
#if UNITY_EDITOR
        if (Time.frameCount % 30 == 0)
        {
            int grounded = 0;

            foreach (var wheel in wheels)
            {
                if (wheel.IsGrounded(groundLayers))
                    grounded++;
            }

            Debug.Log(
                $"Rodas apoiadas: {grounded}/{wheels.Length} | " +
                $"Velocidade X: {body.linearVelocity.x:F2} | " +
                $"Rotação: {body.rotation:F1}"
            );
        }
#endif
    }


    private void ApplyWheelForces()
    {
        int groundedWheels = 0;
        float totalDriveForce = 0f;

        foreach (WheelModule wheel in wheels)
        {
            if (!wheel.IsGrounded(groundLayers))
                continue;

            groundedWheels++;
            totalDriveForce += wheel.DriveForce;
        }

        // Sem rodas em contato, não há tração nem frenagem.
        if (groundedWheels == 0)
            return;

        // O jogador está acelerando.
        if (!Mathf.Approximately(moveInput, 0f))
        {
            if (body.linearVelocity.x * moveInput
                >= maxWheelSpeed)
                return;

            Vector2 force = Vector2.right *
                            (moveInput * totalDriveForce);

            body.AddForce(force, ForceMode2D.Force);
            return;
        }

        // O jogador soltou o controle: aplicar frenagem.
        float velocityX = body.linearVelocity.x;

        if (Mathf.Abs(velocityX) < stopThreshold)
            return;

        float idealBrakeForce =
            -body.mass * velocityX / Time.fixedDeltaTime;

        float maxBrakeForce =
            brakeForcePerWheel * groundedWheels;

        float appliedBrakeForce = Mathf.Clamp(
            idealBrakeForce,
            -maxBrakeForce,
            maxBrakeForce
        );

        body.AddForce(
            Vector2.right * appliedBrakeForce,
            ForceMode2D.Force
        );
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
