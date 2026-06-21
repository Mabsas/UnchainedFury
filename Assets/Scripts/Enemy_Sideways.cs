using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Enemy_Sideways : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] float movementDistance = 2f;
    [SerializeField] float speed = 3f;

    [Header("Damage")]
    [SerializeField] int damage = 5;
    [SerializeField] float damageInterval = 0.4f;
    [SerializeField] LayerMask playerLayer;   // set to Player in Inspector
    [SerializeField] float hitRadius = 0.5f;  // tune to match the saw size
    [SerializeField] Transform hitCenter;     // assign to saw center; defaults to transform

    Rigidbody2D rb;
    float leftEdge, rightEdge;
    bool movingLeft;
    float nextDamageTime;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0;
        rb.freezeRotation = true;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

        if (!hitCenter) hitCenter = transform;

        float x = transform.position.x;
        leftEdge = x - movementDistance;
        rightEdge = x + movementDistance;
    }

    void Update()
    {
        // Move
        float x = rb.position.x;
        float target = movingLeft ? leftEdge : rightEdge;
        float nx = Mathf.MoveTowards(x, target, speed * Time.deltaTime);
        rb.MovePosition(new Vector2(nx, rb.position.y));
        if (Mathf.Approximately(nx, target)) movingLeft = !movingLeft;

        // Damage (query-based; ignores collision matrix)
        if (Time.time >= nextDamageTime)
        {
            Collider2D hit = Physics2D.OverlapCircle(hitCenter.position, hitRadius, playerLayer);
            if (hit)
            {
                var health = hit.GetComponentInParent<Health_L2>();
                if (health) health.TakeDamage(damage); // <-- hero takes damage
                nextDamageTime = Time.time + damageInterval;
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        if (!hitCenter) hitCenter = transform;
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(new Vector3(transform.position.x - movementDistance, transform.position.y),
                        new Vector3(transform.position.x + movementDistance, transform.position.y));
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(hitCenter.position, hitRadius);
    }
}
