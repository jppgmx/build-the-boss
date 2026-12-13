
using System;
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
    [SerializeField, Min(0.01f)] private float accelerationResponseTime = 0.2f;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip audioClip;
    [SerializeField, Min(0.05f)] private float timeToAudio = 0.3f;
    private float audioCooldown;
    private bool thrusterAudioActive;

    [Header("Braking")]
    [SerializeField, Min(0f)]
    private float brakeForcePerWheel = 35f;

    [SerializeField, Min(0.01f)]
    private float brakeResponseTime = 0.25f;

    [SerializeField, Min(0f)]
    private float stopThreshold = 0.05f;

    private Rigidbody2D body;
    private WheelModule[] wheels = Array.Empty<WheelModule>();
    private ThrusterModule[] thrusters = Array.Empty<ThrusterModule>();

    private float moveInput;
    private bool thrustInput;

    private void Awake()
    {
        if (audioSource == null)
            TryGetComponent(out audioSource);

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
        if (moveAction != null && moveAction.action != null)
            moveAction.action.Enable();

        if (thrustAction != null && thrustAction.action != null)
            thrustAction.action.Enable();
    }

    private void OnDisable()
    {
        if (moveAction != null && moveAction.action != null)
            moveAction.action.Disable();

        if (thrustAction != null && thrustAction.action != null)
            thrustAction.action.Disable();

        UpdateThrusterVisuals(false);
        StopThrusterAudio();
    }

    private void Update()
    {
        moveInput = moveAction != null && moveAction.action != null
            ? moveAction.action.ReadValue<float>()
            : 0f;

        thrustInput = thrustAction != null &&
            thrustAction.action != null &&
            thrustAction.action.IsPressed();

        UpdateWheelVisuals();
        UpdateThrusterVisuals(thrustInput);
    }

    private void FixedUpdate()
    {
        ApplyWheelForces();
        ApplyThrusterForces();
        // Para inspecionar os contatos das rodas, use o depurador
        // ou logs temporários no Editor em vez de registrar a cada frame.
    }

    private void UpdateWheelVisuals()
    {
        if (wheels == null || body == null)
            return;

        float velocityX = body.linearVelocity.x;
        float deltaTime = Time.deltaTime;

        foreach (WheelModule wheel in wheels)
        {
            if (wheel != null)
            {
                wheel.UpdateVisualSpin(velocityX, moveInput, deltaTime);
            }
        }
    }

    private void UpdateThrusterVisuals(bool active)
    {
        if (thrusters == null)
            return;

        foreach (ThrusterModule thruster in thrusters)
        {
            if (thruster != null)
            {
                thruster.SetThrustVisual(active);
            }
        }
    }

    private void ApplyWheelForces()
    {
        int groundedWheels = 0;
        float totalDriveForce = 0f;

        foreach (WheelModule wheel in wheels)
        {
            if (wheel == null || !wheel.IsGrounded(groundLayers))
                continue;

            groundedWheels++;
            totalDriveForce += wheel.DriveForce;
        }

        // Sem rodas em contato, não há tração nem frenagem.
        if (groundedWheels == 0)
            return;

        float velocityX = body.linearVelocity.x;

        // O jogador está acelerando ou invertendo a direção.
        if (!Mathf.Approximately(moveInput, 0f))
        {
            // Preserva velocidades extras vindas de propulsores ou impactos na mesma direção.
            if (velocityX * moveInput >= maxWheelSpeed)
                return;

            float targetSpeed = moveInput * maxWheelSpeed;
            float velocityError = targetSpeed - velocityX;
            float responseTime = Mathf.Max(
                accelerationResponseTime,
                Time.fixedDeltaTime
            );

            float desiredForce = body.mass * velocityError / responseTime;
            float appliedForce = Mathf.Clamp(
                desiredForce,
                -totalDriveForce,
                totalDriveForce
            );

            body.AddForce(Vector2.right * appliedForce, ForceMode2D.Force);
            return;
        }

        // O jogador soltou o controle: aplicar frenagem suave proporcional.
        if (Mathf.Abs(velocityX) < stopThreshold)
            return;

        float brakeTime = Mathf.Max(brakeResponseTime, Time.fixedDeltaTime);
        float desiredBrakeForce = -body.mass * velocityX / brakeTime;

        float maxBrakeForce =
            brakeForcePerWheel * groundedWheels;

        float appliedBrakeForce = Mathf.Clamp(
            desiredBrakeForce,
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
        {
            StopThrusterAudio();
            return;
        }

        bool hasActiveThruster = false;

        foreach (ThrusterModule thruster in thrusters)
        {
            if (thruster == null)
                continue;

            hasActiveThruster = true;

            Vector2 force =
                thruster.Direction * thruster.ThrustForce;

            body.AddForceAtPosition(
                force,
                thruster.transform.position,
                ForceMode2D.Force
            );
        }

        if (!hasActiveThruster)
        {
            StopThrusterAudio();
            return;
        }

        if (audioSource != null &&
            audioClip != null &&
            Time.time > audioCooldown)
        {
            audioCooldown = Time.time + timeToAudio;
            thrusterAudioActive = true;
            audioSource.PlayOneShot(audioClip, 1f);
        }
    }

    private void StopThrusterAudio()
    {
        if (!thrusterAudioActive)
            return;

        thrusterAudioActive = false;

        if (audioSource != null && audioSource.isPlaying)
            audioSource.Stop();
    }
}
