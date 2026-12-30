using UnityEngine;

public enum Element
{
    Fire,
    Ice,
    Electricity,
    Wind
}

public class ElementalCombat : MonoBehaviour
{
    public Camera aimCamera;
    public float range = 20f;
    public float cooldown = 0.5f;

    public Element selected;

    [Header("Element VFX")]
    public ParticleSystem firePunchEffect;
    public ParticleSystem icePunchEffect;
    public ParticleSystem electricPunchEffect;
    public ParticleSystem windPunchEffect;
    private float nextCast;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
            selected = Element.Fire;

        if (Input.GetKeyDown(KeyCode.Alpha2))
            selected = Element.Ice;

        if (Input.GetKeyDown(KeyCode.Alpha3))
            selected = Element.Electricity;

        if (Input.GetKeyDown(KeyCode.Alpha4))
            selected = Element.Wind;

        if (Cursor.lockState != CursorLockMode.Locked ||
            !Input.GetMouseButtonDown(0) ||
            Time.time < nextCast ||
            aimCamera == null)
            return;

        nextCast = Time.time + cooldown;

        Ray ray = aimCamera.ViewportPointToRay(
            new Vector3(0.5f, 0.5f, 0f)
        );

        RaycastHit[] hits = Physics.RaycastAll(ray, range);

        System.Array.Sort(hits,
            (a, b) => a.distance.CompareTo(b.distance));

        RaycastHit hit = default;
        bool found = false;

        foreach (RaycastHit candidate in hits)
        {
            if (candidate.collider.transform.IsChildOf(transform))
                continue;

            hit = candidate;
            found = true;
            break;
        }

        if (!found) return;

        Health health =
            hit.collider.GetComponentInParent<Health>();

        if (health == null || health.gameObject == gameObject)
            return;

        // Check whether player is facing the enemy
        Vector3 directionToEnemy =
            health.transform.position - transform.position;

        directionToEnemy.y = 0f;

        if (Vector3.Angle(transform.forward, directionToEnemy) > 45f)
            return;

        // Fire effect
        if (selected == Element.Fire && firePunchEffect != null)
        {
            ParticleSystem effect = Instantiate(
                firePunchEffect,
                hit.point,
                Quaternion.identity
            );

            effect.Play();
            Destroy(effect.gameObject, 3f);
        }

        // Ice effect
        if (selected == Element.Ice && icePunchEffect != null)
        {
            ParticleSystem effect = Instantiate(
                icePunchEffect,
                hit.point,
                Quaternion.identity
            );

            effect.Play();
            Destroy(effect.gameObject, 4f);
        }

        // Electricity effect
        if (selected == Element.Electricity &&
            electricPunchEffect != null)
        {
            ParticleSystem effect = Instantiate(
                electricPunchEffect,
                hit.point,
                Quaternion.identity
            );

            effect.Play();
            Destroy(effect.gameObject, 3f);
        }

        // Wind effect
        if (selected == Element.Wind && windPunchEffect != null)
        {
            ParticleSystem effect = Instantiate(
                windPunchEffect,
                hit.point,
                Quaternion.identity
            );

            effect.Play();
            Destroy(effect.gameObject, 3f);
        }

        float damage =
            selected == Element.Fire ? 25f :
            selected == Element.Electricity ? 18f : 12f;

        health.TakeDamage(damage);

        if (!health.IsAlive) return;

        EnemyBehavior enemy =
            health.GetComponent<EnemyBehavior>();

        if (enemy != null && selected == Element.Ice)
            enemy.Slow(2f);

        if (enemy != null && selected == Element.Wind)
            enemy.Push(transform.forward);
    }
}