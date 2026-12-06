
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class BulletProjectile : MonoBehaviour
{
    [SerializeField, Min(0.1f)]
    private float lifetime = 3f;

    private Rigidbody2D body;
    private Collider2D projectileCollider;
    private Health owner;

    private float damage;
    private bool initialized;
    private bool hasHit;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        projectileCollider = GetComponent<Collider2D>();
    }

    public void Initialize(
        Health shooter,
        Vector2 direction,
        float projectileSpeed,
        float projectileDamage)
    {
        owner = shooter;
        damage = projectileDamage;

        // Impede colisões com as próprias peças.
        if (owner != null)
        {
            Collider2D[] colliders =
                owner.GetComponentsInChildren<Collider2D>();

            foreach (Collider2D collider in colliders)
            {
                Physics2D.IgnoreCollision(
                    projectileCollider,
                    collider,
                    true
                );
            }
        }

        body.gravityScale = 0f;
        Vector2 flightDirection = direction.normalized;

        float angle = Mathf.Atan2(
            flightDirection.y,
            flightDirection.x
        ) * Mathf.Rad2Deg;

        body.SetRotation(angle);

        body.linearVelocity = flightDirection * projectileSpeed;

        initialized = true;

        Destroy(gameObject, lifetime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!initialized || hasHit)
            return;

        if (other.isTrigger)
            return;

        // Tratamento especial para plataformas.
        if (other.gameObject.layer == LayerMask.NameToLayer("Platform"))
        {
            if (body.linearVelocity.y >= -0.01f)
                return;
        }

        Health target = other.GetComponentInParent<Health>();

        // Não atingir o próprio jogador.
        if (target != null && target == owner)
            return;

        hasHit = true;

        if (target != null)
        {
            target.TakeDamage(damage);
        }

        Destroy(gameObject);
    }
}
