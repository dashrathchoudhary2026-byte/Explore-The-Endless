using UnityEngine;

public enum Element { Fire, Ice, Electricity, Wind }

public class ElementalCombat : MonoBehaviour
{
    public Camera aimCamera;
    public float range = 20f;
    public float cooldown = 0.5f;
    public Element selected;
    private float nextCast;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1)) selected = Element.Fire;
        if (Input.GetKeyDown(KeyCode.Alpha2)) selected = Element.Ice;
        if (Input.GetKeyDown(KeyCode.Alpha3)) selected = Element.Electricity;
        if (Input.GetKeyDown(KeyCode.Alpha4)) selected = Element.Wind;
        if (Cursor.lockState != CursorLockMode.Locked || !Input.GetMouseButtonDown(0) || Time.time < nextCast || aimCamera == null) return;
        nextCast = Time.time + cooldown;
        Ray ray = aimCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        RaycastHit[] hits = Physics.RaycastAll(ray, range);
        System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));
        RaycastHit hit = default;
        bool found = false;
        foreach (RaycastHit candidate in hits)
        {
            if (candidate.collider.transform.IsChildOf(transform)) continue;
            hit = candidate;
            found = true;
            break;
        }
        if (!found) return;
        Health health = hit.collider.GetComponentInParent<Health>();
        if (health == null || health.gameObject == gameObject) return;
        float damage = selected == Element.Fire ? 25f : selected == Element.Electricity ? 18f : 12f;
        health.TakeDamage(damage);
        if (!health.IsAlive) return;
        EnemyBehavior enemy = health.GetComponent<EnemyBehavior>();
        if (enemy != null && selected == Element.Ice) enemy.Slow(2f);
        if (enemy != null && selected == Element.Wind) enemy.Push(transform.forward);
    }
}
