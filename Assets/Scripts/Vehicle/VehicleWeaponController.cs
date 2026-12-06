
using UnityEngine;
using UnityEngine.InputSystem;

public class VehicleWeaponController : MonoBehaviour
{
    [Header("Input")]
    [SerializeField]
    private InputActionReference aimAction;

    [SerializeField]
    private InputActionReference fireAction;

    [Header("Camera")]
    [SerializeField]
    private Camera battleCamera;

    private ProjectileWeapon[] weapons;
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

        weapons =
            GetComponentsInChildren<ProjectileWeapon>();

        Debug.Log(
            $"Armas de projéteis instaladas: {weapons.Length}"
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
            weapons == null)
            return;

        Vector2 screenPosition =
            aimAction.action.ReadValue<Vector2>();

        float depth =
            -battleCamera.transform.position.z;

        Vector3 worldPosition =
            battleCamera.ScreenToWorldPoint(
                new Vector3(
                    screenPosition.x,
                    screenPosition.y,
                    depth
                )
            );

        foreach (ProjectileWeapon weapon in weapons)
        {
            weapon.AimAt(worldPosition);
        }

        if (!fireAction.action.IsPressed())
            return;

        foreach (ProjectileWeapon weapon in weapons)
        {
            weapon.TryFire(playerHealth);
        }
    }
}
