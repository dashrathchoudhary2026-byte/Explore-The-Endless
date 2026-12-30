using UnityEngine;

[RequireComponent(typeof(Health))]
public class EnemyHealthBar : MonoBehaviour
{
    public float heightOffset = 1.4f;               // above the capsule's centre
    public Vector2 size = new Vector2(80f, 10f);    // in screen pixels

    private Health health;

    void Awake() => health = GetComponent<Health>();

    void OnGUI()
    {
        Camera cam = Camera.main;
        if (cam == null || !health.IsAlive) return;

        Vector3 screen = cam.WorldToScreenPoint(transform.position + Vector3.up * heightOffset);
        if (screen.z <= 0f) return; // enemy is behind the camera

        // Screen points start at the bottom left, GUI points at the top left
        Rect back = new Rect(screen.x - size.x / 2f, Screen.height - screen.y - size.y / 2f, size.x, size.y);
        float fill = Mathf.Clamp01(health.Current / health.maxHealth);

        Color previous = GUI.color;
        GUI.color = Color.white;
        GUI.DrawTexture(back, Texture2D.whiteTexture);
        GUI.color = Color.red;
        GUI.DrawTexture(new Rect(back.x + 1f, back.y + 1f, (back.width - 2f) * fill, back.height - 2f), Texture2D.whiteTexture);
        GUI.color = previous;
    }
}