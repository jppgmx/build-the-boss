
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class HeroEnergyProjectile : MonoBehaviour
{
    [SerializeField, Min(0.1f)]
    private float lifetime = 4f;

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
        float speed,
        float projectileDamage)
    {
        owner = shooter;
        damage = projectileDamage;

        // Ignorar os colliders do próprio herói.
        if (owner != null)
        {
            foreach (Collider2D collider in
                owner.GetComponentsInChildren<Collider2D>())
            {
                Physics2D.IgnoreCollision(
                    projectileCollider,
                    collider
                );
            }
        }

        body.gravityScale = 0f;
        body.linearVelocity = direction.normalized * speed;

        initialized = true;

        Destroy(gameObject, lifetime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!initialized || hasHit || other.isTrigger)
            return;

        Health target = other.GetComponentInParent<Health>();

        if (target != null && target == owner)
            return;

        // Tratamento especial para plataformas.
        if (other.gameObject.layer == LayerMask.NameToLayer("Platform"))
        {
            if (body.linearVelocity.y >= -0.01f)
                return;
        }

        hasHit = true;

        if (target != null)
            target.TakeDamage(damage);

        Destroy(gameObject);
    }
}
