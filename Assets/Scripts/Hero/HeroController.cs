using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Health))]
public class HeroController : MonoBehaviour
{
    private enum HeroState
    {
        Movement,
        Telegraph,
        Attacking,
        Recovery
    }

    private enum AttackPattern
    {
        Burst,
        Spread,
        Dash
    }

    [Header("References")]
    [SerializeField] private Transform target;
    [SerializeField] private SpriteRenderer visual;
    [SerializeField] private SpriteRenderer gunVisual;
    [SerializeField] private Transform aimPivot;
    [SerializeField] private Transform muzzle;
    [SerializeField] private HeroEnergyProjectile projectilePrefab;

    [Header("Movement")]
    [SerializeField, Min(0f)] private float moveSpeed = 5.5f;
    [SerializeField, Min(0f)] private float preferredDistance = 5f;
    [SerializeField] private float hoverHeight = 2.5f;
    [SerializeField] private float minHoverHeight = 0f;
    [SerializeField] private float maxHoverHeight = 4.2f;
    [SerializeField, Min(0f)] private float hoverBobAmplitude = 0.45f;
    [SerializeField, Min(0f)] private float hoverBobFrequency = 2.2f;
    [SerializeField] private float minX = -12.5f;
    [SerializeField] private float maxX = 12.5f;
    [SerializeField] private float minY = -4.8f;
    [SerializeField] private float maxY = 5.5f;

    [Header("State durations")]
    [SerializeField, Min(0.1f)] private float movementDuration = 1.4f;
    [SerializeField, Min(0.1f)] private float attackDuration = 0.55f;
    [SerializeField, Min(0.1f)] private float recoveryDuration = 0.8f;

    [Header("Attack")]
    [SerializeField, Min(0.1f)] private float projectileSpeed = 13f;
    [SerializeField, Min(0f)] private float projectileDamage = 12f;
    [SerializeField, Min(1)] private int burstShotCount = 3;
    [SerializeField, Min(0.05f)] private float burstShotInterval = 0.15f;
    [SerializeField, Min(1)] private int spreadShotCount = 3;
    [SerializeField, Min(0f)] private float spreadAngleStep = 12f;
    [SerializeField] private GameObject attackIndicator;

    [Header("Dash Attack")]
    [SerializeField, Min(1f)] private float dashSpeed = 16f;
    [SerializeField, Min(0.1f)] private float dashMaxDuration = 0.65f;
    [SerializeField, Min(0f)] private float dashDamage = 24f;
    [SerializeField, Min(0.1f)] private float dashHitRadius = 0.9f;

    [Header("Phases")]
    [SerializeField, Range(0.1f, 0.9f)] private float phase2Threshold = 0.5f;
    [SerializeField, Range(0.05f, 0.5f)] private float phase3Threshold = 0.15f;
    [SerializeField, Min(1f)] private float phase2SpeedMultiplier = 1.25f;
    [SerializeField, Min(1f)] private float phase3SpeedMultiplier = 1.55f;
    [SerializeField, Range(0.3f, 1f)] private float phase2CooldownMultiplier = 0.78f;
    [SerializeField, Range(0.3f, 1f)] private float phase3CooldownMultiplier = 0.55f;
    [SerializeField, Min(1f)] private float phase3ProjectileSpeedMultiplier = 1.2f;
    [SerializeField, Min(1)] private int phase3BurstShotCount = 5;
    [SerializeField, Min(1)] private int phase3SpreadShotCount = 5;
    [SerializeField, Min(0f)] private float phase3SpreadAngleStep = 10f;
    [SerializeField, Min(1f)] private float phase3DashSpeedMultiplier = 1.25f;
    [SerializeField, Min(0f)] private float phase3DashDamage = 30f;

    private Rigidbody2D body;
    private Health health;
    private Health targetHealth;

    private HeroState state;
    private AttackPattern currentPattern;
    private float stateTimer;
    private int attackIndex;

    private float targetAltitude;
    private float preferredSide = 1f;

    private int remainingBurstShots;
    private float burstTimer;

    private Vector2 dashTarget;
    private bool dashHitApplied;
    private Vector2 lockedAimDirection = Vector2.left;

    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip audioClip;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        health = GetComponent<Health>();

        if (gunVisual == null)
        {
            Transform gunTransform = transform.Find("Herogun");

            if (gunTransform != null)
                gunVisual = gunTransform.GetComponent<SpriteRenderer>();
        }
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

        targetAltitude = hoverHeight;
        preferredSide = body.position.x >= target.position.x ? 1f : -1f;

        ChangeState(HeroState.Movement);
    }

    private void Update()
    {
        if (Time.timeScale == 0f || health.IsDead || targetHealth.IsDead)
            return;

        UpdateVisualTint();

        bool trackTarget =
            state != HeroState.Attacking || currentPattern != AttackPattern.Dash;

        if (trackTarget)
            AimAtPlayer();

        if (state == HeroState.Attacking)
        {
            UpdateAttacking();
            return;
        }

        stateTimer -= Time.deltaTime;

        if (stateTimer > 0f)
            return;

        switch (state)
        {
            case HeroState.Movement:
                currentPattern = ChooseNextPattern();
                ChangeState(HeroState.Telegraph);
                break;

            case HeroState.Telegraph:
                StartAttackExecution();
                break;

            case HeroState.Recovery:
                PickNextMovementTarget();
                ChangeState(HeroState.Movement);
                break;
        }
    }

    private void FixedUpdate()
    {
        if (health.IsDead ||
            targetHealth == null ||
            targetHealth.IsDead)
            return;

        if (state == HeroState.Movement)
        {
            MoveHovering();
            return;
        }

        if (state == HeroState.Attacking && currentPattern == AttackPattern.Dash)
        {
            MoveDashing();
        }
    }

    private int GetCurrentPhase()
    {
        if (health == null || health.MaxHealth <= 0f)
            return 1;

        float ratio = health.CurrentHealth / health.MaxHealth;

        if (ratio <= phase3Threshold)
            return 3;

        if (ratio <= phase2Threshold)
            return 2;

        return 1;
    }

    private float GetSpeedMultiplier(int phase)
    {
        return phase switch
        {
            3 => phase3SpeedMultiplier,
            2 => phase2SpeedMultiplier,
            _ => 1f
        };
    }

    private float GetCooldownMultiplier(int phase)
    {
        return phase switch
        {
            3 => phase3CooldownMultiplier,
            2 => phase2CooldownMultiplier,
            _ => 1f
        };
    }

    private AttackPattern ChooseNextPattern()
    {
        int phase = GetCurrentPhase();
        int step = attackIndex++;

        if (phase == 1)
        {
            return (step % 2 == 0)
                ? AttackPattern.Burst
                : AttackPattern.Spread;
        }

        // Fases 2 e 3 alternam Rajada, Leque e Investida.
        return (step % 3) switch
        {
            0 => AttackPattern.Burst,
            1 => AttackPattern.Dash,
            _ => AttackPattern.Spread
        };
    }

    private void ChangeState(HeroState nextState)
    {
        state = nextState;

        if (attackIndicator != null)
        {
            attackIndicator.SetActive(nextState == HeroState.Telegraph);
        }

        int phase = GetCurrentPhase();
        float cooldownScale = GetCooldownMultiplier(phase);

        switch (state)
        {
            case HeroState.Movement:
                stateTimer = movementDuration * cooldownScale;
                break;

            case HeroState.Telegraph:
                // Mantém janela de reação legível mesmo na Fase 3.
                float telegraphScale = phase == 3 ? 0.75f : (phase == 2 ? 0.88f : 1f);
                stateTimer = attackDuration * telegraphScale;
                break;

            case HeroState.Attacking:
                stateTimer = 0f;
                break;

            case HeroState.Recovery:
                stateTimer = recoveryDuration * cooldownScale;
                break;
        }

        UpdateVisualTint();
    }

    private void StartAttackExecution()
    {
        int phase = GetCurrentPhase();

        switch (currentPattern)
        {
            case AttackPattern.Burst:
                ChangeState(HeroState.Attacking);
                remainingBurstShots = phase == 3 ? phase3BurstShotCount : burstShotCount;
                burstTimer = 0f;
                break;

            case AttackPattern.Spread:
                FireSpread(phase);
                ChangeState(HeroState.Recovery);
                break;

            case AttackPattern.Dash:
                BeginDash(phase);
                ChangeState(HeroState.Attacking);
                stateTimer = dashMaxDuration;
                break;
        }
    }

    private void UpdateAttacking()
    {
        int phase = GetCurrentPhase();

        if (currentPattern == AttackPattern.Burst)
        {
            burstTimer -= Time.deltaTime;

            if (burstTimer <= 0f)
            {
                FireSingle(GetAimDirection(), GetEffectiveProjectileSpeed(phase));
                remainingBurstShots--;

                if (remainingBurstShots <= 0)
                {
                    ChangeState(HeroState.Recovery);
                }
                else
                {
                    float intervalScale = phase == 3 ? 0.72f : (phase == 2 ? 0.85f : 1f);
                    burstTimer = burstShotInterval * intervalScale;
                }
            }

            return;
        }

        if (currentPattern == AttackPattern.Dash)
        {
            stateTimer -= Time.deltaTime;

            bool reachedTarget =
                Vector2.Distance(body.position, dashTarget) <= 0.35f;

            if (dashHitApplied || reachedTarget || stateTimer <= 0f)
            {
                ChangeState(HeroState.Recovery);
            }
        }
    }

    private void BeginDash(int phase)
    {
        dashHitApplied = false;

        Vector2 toTarget = (Vector2)target.position - body.position;
        lockedAimDirection = toTarget.sqrMagnitude > 0.0001f
            ? toTarget.normalized
            : Vector2.left;

        // Mira um pouco além do alvo para uma investida decidida, respeitando os limites da arena.
        Vector2 overshoot = (Vector2)target.position + lockedAimDirection * 1.5f;

        dashTarget = new Vector2(
            Mathf.Clamp(overshoot.x, minX, maxX),
            Mathf.Clamp(overshoot.y, minY, maxY)
        );

        ApplyAimRotation(lockedAimDirection);
    }

    private void MoveHovering()
    {
        int phase = GetCurrentPhase();
        float effectiveSpeed = moveSpeed * GetSpeedMultiplier(phase);

        float desiredX = Mathf.Clamp(
            target.position.x + preferredSide * preferredDistance,
            minX,
            maxX
        );

        // Se encostou no limite da arena muito perto do jogador, troca de lado.
        if (Mathf.Abs(desiredX - target.position.x) < preferredDistance * 0.45f)
        {
            preferredSide = -preferredSide;
            desiredX = Mathf.Clamp(
                target.position.x + preferredSide * preferredDistance,
                minX,
                maxX
            );
        }

        float bobOffset = Mathf.Sin(Time.time * hoverBobFrequency) * hoverBobAmplitude;
        float desiredY = Mathf.Clamp(targetAltitude + bobOffset, minY, maxY);

        Vector2 destination = new Vector2(desiredX, desiredY);

        Vector2 nextPosition = Vector2.MoveTowards(
            body.position,
            destination,
            effectiveSpeed * Time.fixedDeltaTime
        );

        body.MovePosition(nextPosition);
    }

    private void MoveDashing()
    {
        int phase = GetCurrentPhase();
        float effectiveDashSpeed = phase == 3
            ? dashSpeed * phase3DashSpeedMultiplier
            : dashSpeed;

        Vector2 nextPosition = Vector2.MoveTowards(
            body.position,
            dashTarget,
            effectiveDashSpeed * Time.fixedDeltaTime
        );

        body.MovePosition(nextPosition);

        if (dashHitApplied)
            return;

        Collider2D[] hits = Physics2D.OverlapCircleAll(
            nextPosition,
            dashHitRadius
        );

        foreach (Collider2D hit in hits)
        {
            if (hit.isTrigger)
                continue;

            Health hitHealth = hit.GetComponentInParent<Health>();

            if (hitHealth == null || hitHealth == health)
                continue;

            float effectiveDamage = phase == 3 ? phase3DashDamage : dashDamage;
            hitHealth.TakeDamage(effectiveDamage);
            dashHitApplied = true;
            break;
        }
    }

    private void PickNextMovementTarget()
    {
        // Alterna altitude entre baixa, média e alta (acompanhando também máquinas aéreas).
        float midHeight = (minHoverHeight + maxHoverHeight) * 0.5f;
        float playerTrackedHeight = Mathf.Clamp(
            target.position.y + 2.2f,
            minHoverHeight,
            maxHoverHeight
        );

        targetAltitude = (attackIndex % 3) switch
        {
            0 => playerTrackedHeight,
            1 => maxHoverHeight,
            _ => midHeight
        };

        // Troca de lado periodicamente para evitar batalha estática num canto.
        if (attackIndex % 2 == 0)
            preferredSide = -preferredSide;
    }

    private void AimAtPlayer()
    {
        Vector2 direction = GetAimDirection();

        if (direction.sqrMagnitude < 0.0001f)
            return;

        ApplyAimRotation(direction);
    }

    private Vector2 GetAimDirection()
    {
        Vector2 direction =
            (Vector2)target.position -
            (Vector2)aimPivot.position;

        return direction.sqrMagnitude > 0.0001f
            ? direction.normalized
            : Vector2.left;
    }

    private void ApplyAimRotation(Vector2 direction)
    {
        float angle = Mathf.Atan2(
            direction.y,
            direction.x
        ) * Mathf.Rad2Deg;

        aimPivot.rotation = Quaternion.Euler(0f, 0f, angle);

        bool facingLeft = direction.x < 0f;
        visual.flipX = facingLeft;

        if (gunVisual != null)
        {
            gunVisual.transform.rotation = aimPivot.rotation;
            gunVisual.flipY = facingLeft;
        }
    }

    private void UpdateVisualTint()
    {
        int phase = GetCurrentPhase();

        if (phase == 3)
        {
            // Pulsação clara de fúria na Fase 3 (< 15% de vida).
            float pulse = 0.5f + 0.5f * Mathf.Sin(Time.time * 16f);
            visual.color = Color.Lerp(
                new Color(1f, 0.72f, 0.72f, 1f),
                new Color(1f, 0.35f, 0.35f, 1f),
                pulse
            );
        }
        else if (phase == 2)
        {
            visual.color = new Color(1f, 0.92f, 0.88f, 1f);
        }
        else
        {
            visual.color = Color.white;
        }

        if (gunVisual == null)
            return;

        if (state == HeroState.Telegraph)
        {
            // A arma brilha para sinalizar claramente mira e disparo/investida iminente.
            gunVisual.color = (currentPattern == AttackPattern.Dash || phase == 3)
                ? new Color(1f, 0.35f, 0.25f, 1f)
                : new Color(1f, 0.92f, 0.35f, 1f);
        }
        else if (phase == 3)
        {
            gunVisual.color = new Color(1f, 0.65f, 0.55f, 1f);
        }
        else
        {
            gunVisual.color = Color.white;
        }
    }

    private float GetEffectiveProjectileSpeed(int phase)
    {
        return phase == 3
            ? projectileSpeed * phase3ProjectileSpeedMultiplier
            : projectileSpeed;
    }

    private void FireSpread(int phase)
    {
        int count = phase == 3 ? phase3SpreadShotCount : spreadShotCount;
        float step = phase == 3 ? phase3SpreadAngleStep : spreadAngleStep;
        float speed = GetEffectiveProjectileSpeed(phase);

        Vector2 baseDirection = GetAimDirection();
        float baseAngle = Mathf.Atan2(baseDirection.y, baseDirection.x) * Mathf.Rad2Deg;
        float startAngle = baseAngle - step * (count - 1) * 0.5f;

        for (int i = 0; i < count; i++)
        {
            float rad = (startAngle + step * i) * Mathf.Deg2Rad;
            Vector2 dir = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));
            FireSingle(dir, speed);
        }
    }

    private void FireSingle(Vector2 direction, float speed)
    {
        if (projectilePrefab == null || direction.sqrMagnitude < 0.0001f)
            return;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        if (audioSource != null && audioClip != null)
            audioSource.PlayOneShot(audioClip, 1f);

        HeroEnergyProjectile projectile = Instantiate(
            projectilePrefab,
            muzzle.position,
            Quaternion.Euler(0f, 0f, angle)
        );

        projectile.Initialize(
            health,
            direction,
            speed,
            projectileDamage
        );
    }

    private void OnDied(Health source)
    {
        if (attackIndicator != null)
            attackIndicator.SetActive(false);

        visual.color = Color.white;

        if (gunVisual != null)
            gunVisual.color = Color.white;

        enabled = false;
    }
}
