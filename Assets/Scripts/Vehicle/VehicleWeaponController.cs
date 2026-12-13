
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

    private WeaponBase[] weapons;
    private Health playerHealth;

    private void OnEnable()
    {
        if (aimAction != null && aimAction.action != null)
            aimAction.action.Enable();

        if (fireAction != null && fireAction.action != null)
            fireAction.action.Enable();
    }

    private void OnDisable()
    {
        StopAllLasers();

        if (aimAction != null && aimAction.action != null)
            aimAction.action.Disable();

        if (fireAction != null && fireAction.action != null)
            fireAction.action.Disable();
    }

    private void Start()
    {
        playerHealth = GetComponent<Health>();

        weapons = GetComponentsInChildren<WeaponBase>();

        Debug.Log($"Armas instaladas: {weapons.Length}");
    }

    private void Update()
    {
        if (Time.timeScale == 0f ||
            playerHealth == null ||
            playerHealth.IsDead ||
            battleCamera == null ||
            aimAction == null ||
            aimAction.action == null ||
            fireAction == null ||
            fireAction.action == null ||
            weapons == null)
        {
            StopAllLasers();
            return;
        }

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

        foreach (var weapon in weapons)
        {
            weapon.AimAt(worldPosition);
        }

        bool isFiring = fireAction.action.IsPressed();
        if(isFiring)
        {
            foreach (var weapon in weapons)
            {
                weapon.TryFire();
            }
            return;
        }
        
        StopAllLasers();
    }

    private void StopAllLasers()
    {
        if (weapons == null)
            return;

        foreach (WeaponBase weapon in weapons)
        {
            if (weapon is LaserWeapon laser)
                laser.Stop();
        }
    }
}
