using UnityEngine;
using UnityEngine.SceneManagement;

public class ArenaHUD : MonoBehaviour
{
    public Health playerHealth;
    public Health enemyHealth;
    public ElementalCombat combat;
    private bool ended;
    private bool won;

    void Update()
    {
        if (!ended && playerHealth != null && enemyHealth != null)
        {
            if (!playerHealth.IsAlive || !enemyHealth.IsAlive)
            {
                ended = true;
                won = playerHealth.IsAlive;
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
                if (combat != null) combat.enabled = false;
                if (combat != null && combat.aimCamera != null)
                {
                    OrbitCamera orbit = combat.aimCamera.GetComponent<OrbitCamera>();
                    if (orbit != null) orbit.enabled = false;
                }
                ThirdPersonController movement = playerHealth.GetComponent<ThirdPersonController>();
                if (movement != null) movement.enabled = false;
            }
        }
        if (ended && Input.GetKeyDown(KeyCode.R))
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void OnGUI()
    {
        const int size = 20;
        GUIStyle label = new GUIStyle(GUI.skin.label) { fontSize = size, normal = { textColor = Color.white } };
        GUI.Box(new Rect(7, 7, 150, 112), "");
       
        if (combat != null)
            GUI.Label(new Rect(24, 76, 280, 28), $"Element  {combat.selected}", label);
        GUI.Label(new Rect(12, Screen.height - 32, 450, 28), "1–4 Element   Click Cast   Shift Sprint", label);
       if (!ended)
{
    return;
}
        Rect panel = new Rect(Screen.width / 2f - 150, Screen.height / 2f - 55, 300, 110);
        GUI.Box(panel, "");
        GUI.Label(new Rect(panel.x + 20, panel.y + 12, 270, 32), won ? "Arena victory!" : "Defeated", label);
        GUI.Label(new Rect(panel.x + 20, panel.y + 50, 270, 32), "Press R to restart", label);
    }
}
