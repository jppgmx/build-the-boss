
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Health))]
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
    private LaserWeapon[] lasers;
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
        foreach (LaserWeapon laser in (lasers ?? new LaserWeapon[0]))
            laser.Stop();
    }

    private void Start()
    {
        playerHealth = GetComponent<Health>();

        weapons =
            GetComponentsInChildren<ProjectileWeapon>();
        lasers =
            GetComponentsInChildren<LaserWeapon>();

        Debug.Log(
            $"Armas de projéteis instaladas: {weapons.Length}"
        );
        Debug.Log(
            $"Armas de laser instaladas: {lasers.Length}"
        );
    }

    private void Update()
    {
        if (Time.timeScale == 0f)
        {
            if (lasers != null)
            {
                foreach (LaserWeapon laser in lasers)
                    laser.Stop();
            }
            return;
        }
        else if (playerHealth == null ||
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

        foreach (LaserWeapon laser in lasers)
        {
            laser.AimAt(worldPosition);
        }

        bool firing = fireAction.action.IsPressed();

        if (firing)
        {
            foreach (ProjectileWeapon weapon in weapons)
            {
                weapon.TryFire(playerHealth);
            }
        }

        // Chamado tanto ao pressionar quanto ao soltar.
        foreach (LaserWeapon laser in lasers)
        {
            laser.SetFiring(playerHealth, firing);
        }
    }
}
