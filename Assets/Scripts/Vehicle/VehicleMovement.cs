using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class VehicleMovement : MonoBehaviour
{
    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private float moveSpeed = 5f;

    private Rigidbody2D body;
    private VehicleLocomotion currentLocomotion;
    private float horizontalInput;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        currentLocomotion = GetComponent<VehicleLocomotion>();

        if (currentLocomotion != null)
            Debug.LogWarning(
                "VehicleMovement é legado. Remova-o do Player que utiliza VehicleLocomotion.",
                this
            );
    }

    private void OnEnable()
    {
        moveAction?.action?.Enable();
    }

    private void OnDisable()
    {
        moveAction?.action?.Disable();
    }

    private void Update()
    {
        horizontalInput = moveAction?.action != null
            ? moveAction.action.ReadValue<float>()
            : 0f;
    }

    private void FixedUpdate()
    {
        // Não sobrescrever as forças da locomoção modular.
        if (currentLocomotion != null && currentLocomotion.isActiveAndEnabled)
            return;

        body.linearVelocity = new Vector2(
            horizontalInput * moveSpeed,
            body.linearVelocity.y
        );
    }
}