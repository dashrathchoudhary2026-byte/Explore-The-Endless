using UnityEngine;

[RequireComponent(typeof(Health))]
public class EnemyBehavior : MonoBehaviour
{
    public Transform player;
    public float speed = 2f;
    public float attackRange = 1.8f;
    public float damage = 10f;
    public float attackInterval = 1f;
    public Animator animator;
    private Health health;
    private Health playerHealth;
    private float nextAttack;
    private float slowUntil;

    void Start()
    {
        health = GetComponent<Health>();
        if (player != null) playerHealth = player.GetComponent<Health>();
    }

    void Update()
    {
        if (!health.IsAlive)
        {
            gameObject.SetActive(false);
            return;
        }
        if (player == null || (playerHealth != null && !playerHealth.IsAlive)) return;
        Vector3 delta = player.position - transform.position;
        delta.y = 0f;
        if (animator != null)
         animator.SetFloat("Speed", delta.magnitude > attackRange ? 1f : 0f);

        if (delta.magnitude > attackRange)
        {
            Vector3 direction = delta.normalized;
            transform.rotation = Quaternion.LookRotation(direction);
            transform.position += direction * speed * (Time.time < slowUntil ? 0.4f : 1f) * Time.deltaTime;
        }
        else if (Time.time >= nextAttack && playerHealth != null)
        {
            if(animator != null)
                animator.SetTrigger("Attack");
            
            playerHealth.TakeDamage(damage);
            nextAttack = Time.time + attackInterval;
        }
    }

    public void Slow(float duration) => slowUntil = Time.time + duration;
    public void Push(Vector3 direction)
    {
        direction.y = 0f;
        transform.position += direction.normalized * 2f;
    }
}
