
using UnityEngine;
using UnityEngine.InputSystem;

public class VehicleWeaponController : MonoBehaviour
{
    [Header("Input")]
    [SerializeField] private InputActionReference aimAction;
    [SerializeField] private InputActionReference fireAction;

    [Header("Camera")]
    [SerializeField] private Camera battleCamera;

    private CannonWeapon[] cannons;
    private Health playerHealth;

    private void OnEnable()
    {
        aimAction?.action?.Enable();
        fireAction?.action?.Enable();
    }

    private void OnDisable()
    {
        aimAction?.action?.Disable();
        fireAction?.action?.Disable();
    }

    private void Start()
    {
        playerHealth = GetComponent<Health>();

        // Os módulos já foram construídos no Awake
        // pelo ArenaVehicleBuilder.
        cannons = GetComponentsInChildren<CannonWeapon>();

        Debug.Log(
            $"Canhões instalados: {cannons.Length}"
        );
    }

    private void Update()
    {
        if (Time.timeScale == 0f ||
            playerHealth == null ||
            playerHealth.IsDead ||
            battleCamera == null ||
            aimAction == null ||
            fireAction == null ||
            cannons == null)
            return;

        Vector2 screenPosition =
            aimAction.action.ReadValue<Vector2>();

        // A Arena utiliza o plano Z = 0.
        float depth = -battleCamera.transform.position.z;

        Vector3 worldPosition =
            battleCamera.ScreenToWorldPoint(
                new Vector3(
                    screenPosition.x,
                    screenPosition.y,
                    depth
                )
            );

        foreach (CannonWeapon cannon in cannons)
        {
            cannon.AimAt(worldPosition);
        }

        if (!fireAction.action.IsPressed())
            return;

        foreach (CannonWeapon cannon in cannons)
        {
            cannon.TryFire(playerHealth);
        }
    }
}
