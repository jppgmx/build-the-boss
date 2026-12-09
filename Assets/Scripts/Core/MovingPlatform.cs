
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class MovingPlatform : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField]
    private Vector2 direction = Vector2.right;

    [SerializeField, Min(0f)]
    private float range = 1.5f;

    [SerializeField, Min(0f)]
    private float speed = 1f;

    private Rigidbody2D body;
    private Vector2 origin;
    private float elapsed;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        origin = body.position;
    }

    private void FixedUpdate()
    {
        if (range <= 0f ||
            speed <= 0f ||
            direction.sqrMagnitude <= 0.0001f)
        {
            return;
        }

        elapsed += Time.fixedDeltaTime;

        float offset = Mathf.PingPong(
            elapsed * speed + range,
            range * 2f
        ) - range;

        Vector2 target = origin +
            direction.normalized * offset;

        body.MovePosition(target);
    }
}
