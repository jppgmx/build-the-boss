
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Health))]
public class HeroController : MonoBehaviour
{
    private enum HeroState
    {
        Movement,
        Attack,
        Recovery
    }

    [Header("References")]
    [SerializeField] private Transform target;
    [SerializeField] private SpriteRenderer visual;
    [SerializeField] private Transform aimPivot;
    [SerializeField] private Transform muzzle;
    [SerializeField] private HeroEnergyProjectile projectilePrefab;

    [Header("Movement")]
    [SerializeField, Min(0f)] private float moveSpeed = 3f;
    [SerializeField, Min(0f)] private float preferredDistance = 4f;
    [SerializeField] private float hoverHeight = 2.5f;
    [SerializeField] private float minX = -8f;
    [SerializeField] private float maxX = 8f;

    [Header("State durations")]
    [SerializeField, Min(0.1f)] private float movementDuration = 2.5f;
    [SerializeField, Min(0.1f)] private float attackDuration = 0.8f;
    [SerializeField, Min(0.1f)] private float recoveryDuration = 1.5f;

    [Header("Attack")]
    [SerializeField, Min(0.1f)] private float projectileSpeed = 9f;
    [SerializeField, Min(0f)] private float projectileDamage = 10f;
    [SerializeField] private GameObject attackIndicator;

    private Rigidbody2D body;
    private Health health;
    private Health targetHealth;

    private HeroState state;
    private float stateTimer;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        health = GetComponent<Health>();
    }

    private void OnEnable()
    {
        if (health != null)
            health.Died += OnDied;
    }

    private void OnDisable()
    {
        if (health != null)
            health.Died -= OnDied;
    }

    private void Start()
    {
        if (target == null ||
            visual == null ||
            aimPivot == null ||
            muzzle == null ||
            projectilePrefab == null)
        {
            Debug.LogError(
                "HeroController: referências ausentes.",
                this
            );

            enabled = false;
            return;
        }

        targetHealth = target.GetComponent<Health>();

        if (targetHealth == null)
        {
            Debug.LogError("O alvo não possui Health.", this);
            enabled = false;
            return;
        }

        ChangeState(HeroState.Movement);
    }

    private void Update()
    {
        if (health.IsDead || targetHealth.IsDead)
            return;

        AimAtPlayer();

        stateTimer -= Time.deltaTime;

        if (stateTimer > 0f)
            return;

        switch (state)
        {
            case HeroState.Movement:
                ChangeState(HeroState.Attack);
                break;

            case HeroState.Attack:
                Fire();
                ChangeState(HeroState.Recovery);
                break;

            case HeroState.Recovery:
                ChangeState(HeroState.Movement);
                break;
        }
    }

    private void FixedUpdate()
    {
        if (health.IsDead ||
            targetHealth == null ||
            targetHealth.IsDead ||
            state != HeroState.Movement)
            return;

        float side = Mathf.Sign(
            body.position.x - target.position.x
        );

        if (side == 0f)
            side = 1f;

        float desiredX = Mathf.Clamp(
            target.position.x + side * preferredDistance,
            minX,
            maxX
        );

        Vector2 destination = new Vector2(
            desiredX,
            hoverHeight
        );

        Vector2 nextPosition = Vector2.MoveTowards(
            body.position,
            destination,
            moveSpeed * Time.fixedDeltaTime
        );

        body.MovePosition(nextPosition);
    }

    private void ChangeState(HeroState nextState)
    {
        state = nextState;
        if (attackIndicator != null)
        {
            attackIndicator.SetActive(
                nextState == HeroState.Attack
            );
        }

        switch (state)
        {
            case HeroState.Movement:
                stateTimer = movementDuration;
                visual.color = new Color(0.2f, 0.5f, 1f);
                break;

            case HeroState.Attack:
                stateTimer = attackDuration;
                visual.color = Color.yellow;
                break;

            case HeroState.Recovery:
                stateTimer = recoveryDuration;
                visual.color = Color.green;
                break;
        }
    }

    private void AimAtPlayer()
    {
        Vector2 direction =
            (Vector2)target.position -
            (Vector2)aimPivot.position;

        if (direction.sqrMagnitude < 0.0001f)
            return;

        float angle = Mathf.Atan2(
            direction.y,
            direction.x
        ) * Mathf.Rad2Deg;

        aimPivot.rotation = Quaternion.Euler(
            0f, 0f, angle
        );
    }

    private void Fire()
    {
        if (projectilePrefab == null)
            return;

        Vector2 direction =
            (Vector2)target.position -
            (Vector2)muzzle.position;

        if (direction.sqrMagnitude < 0.0001f)
            return;

        HeroEnergyProjectile projectile = Instantiate(
            projectilePrefab,
            muzzle.position,
            muzzle.rotation
        );

        projectile.Initialize(
            health,
            direction,
            projectileSpeed,
            projectileDamage
        );
    }

    private void OnDied(Health source)
    {
        if (attackIndicator != null)
            attackIndicator.SetActive(false);

        enabled = false;
    }
}
