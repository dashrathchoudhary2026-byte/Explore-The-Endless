using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Health))]
public class EnemyDefeatAnimation : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private Behaviour enemyBehavior;
    [SerializeField] private float disableDelay = 2f;

    private Health health;

    private void Awake()
    {
        health = GetComponent<Health>();

        if (animator == null)
            animator = GetComponentInChildren<Animator>();
    }

    private void OnEnable()
    {
        health.Defeated += OnDefeated;
    }

    private void OnDisable()
    {
        health.Defeated -= OnDefeated;
    }

    private void OnDefeated(Health defeatedHealth)
    {
        if (enemyBehavior != null)
            enemyBehavior.enabled = false;

        if (animator != null)
            animator.SetTrigger("Defeat");

        StartCoroutine(DisableAfterAnimation());
    }

    private IEnumerator DisableAfterAnimation()
    {
        yield return new WaitForSeconds(disableDelay);
        gameObject.SetActive(false);
    }
}