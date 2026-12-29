
using UnityEngine;

[RequireComponent(typeof(Health))]
public class EnemyBehavior : MonoBehaviour
{
    public Transform player;
    public float speed = 2f;
    public float attackRange = 1.8f;
    public float damage = 10f;
    public float attackInterval = 1f;

    [Header("Wall Collision")]
    [SerializeField] private float collisionSkin = 0.03f;
    [SerializeField] private float fallbackRadius = 0.35f;
    [SerializeField] private float fallbackHeight = 1.8f;

    private Health health;
    private Health playerHealth;
    private Collider bodyCollider;
    private float nextAttack;
    private float slowUntil;
    private Animator animator;
    void Start()
    {
        health = GetComponent<Health>();
        bodyCollider = GetComponent<Collider>();

        if (bodyCollider == null)
            bodyCollider = GetComponentInChildren<Collider>();

        if (player != null)
            playerHealth = player.GetComponent<Health>();

        animator = GetComponentInChildren<Animator>();
    }

    void Update()
    {
        if (!health.IsAlive)
        {
            gameObject.SetActive(false);
            return;
        }

        if (player == null ||
            (playerHealth != null && !playerHealth.IsAlive))
            return;

        Vector3 delta = player.position - transform.position;
        delta.y = 0f;
        if (delta.magnitude > attackRange)
{
    animator.SetFloat("Speed", 1f);
}
else
{
    animator.SetFloat("Speed", 0f);
}

        if (delta.magnitude > attackRange)
        {
            animator.SetBool("Attack", false); // Reset attack
            animator.SetFloat("Speed", 1f);
            Vector3 direction = delta.normalized;
            transform.rotation = Quaternion.LookRotation(direction);

            float slowMultiplier =
                Time.time < slowUntil ? 0.4f : 1f;

            MoveWithWallCollision(
                direction * speed * slowMultiplier * Time.deltaTime
            );
        }
        else if (Time.time >= nextAttack && playerHealth != null)
        {
            animator.SetFloat("Speed", 0f);
            animator.SetBool("Attack", true);
            playerHealth.TakeDamage(damage);
            nextAttack = Time.time + attackInterval;
        }
    }

    private void MoveWithWallCollision(Vector3 movement)
    {
        float distance = movement.magnitude;
        if (distance <= 0f) return;

        Vector3 direction = movement / distance;
        Vector3 bottom;
        Vector3 top;
        float radius;

        if (bodyCollider != null)
        {
            Bounds bounds = bodyCollider.bounds;
            radius = Mathf.Max(
                0.05f,
                Mathf.Min(bounds.extents.x, bounds.extents.z) * 0.9f
            );

            float halfSegment =
                Mathf.Max(0f, bounds.extents.y - radius);

            bottom = bounds.center + Vector3.down * halfSegment;
            top = bounds.center + Vector3.up * halfSegment;
        }
        else
        {
            radius = fallbackRadius;
            Vector3 center =
                transform.position + Vector3.up * (fallbackHeight * 0.5f);

            float halfSegment =
                Mathf.Max(0f, fallbackHeight * 0.5f - radius);

            bottom = center + Vector3.down * halfSegment;
            top = center + Vector3.up * halfSegment;
        }

        RaycastHit[] hits = Physics.CapsuleCastAll(
            bottom,
            top,
            radius,
            direction,
            distance + collisionSkin,
            Physics.DefaultRaycastLayers,
            QueryTriggerInteraction.Ignore
        );

        float allowedDistance = distance;

        foreach (RaycastHit hit in hits)
        {
            if (hit.collider == null) continue;

            if (hit.collider.transform == transform ||
                hit.collider.transform.IsChildOf(transform))
                continue;

            allowedDistance = Mathf.Min(
                allowedDistance,
                Mathf.Max(0f, hit.distance - collisionSkin)
            );
        }

        transform.position += direction * allowedDistance;
    }

    public void Slow(float duration)
    {
        slowUntil = Time.time + duration;
    }

    public void Push(Vector3 direction)
    {
        direction.y = 0f;

        if (direction.sqrMagnitude > 0f)
            MoveWithWallCollision(direction.normalized * 2f);
    }
}
