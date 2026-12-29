
using UnityEngine;
using UnityEngine.SceneManagement;

public class ArenaHUD : MonoBehaviour
{
    public Health playerHealth;

    // All enemies in the arena
    public Health[] enemies;

    public ElementalCombat combat;

    private bool ended;
    private bool won;

    void Update()
    {
        if (ended) 
        {
            if (Input.GetKeyDown(KeyCode.R))
                SceneManager.LoadScene(
                    SceneManager.GetActiveScene().buildIndex
                );

            return;
        }

        // Player defeated
        if (playerHealth == null || !playerHealth.IsAlive)
        {
            EndGame(false);
            return;
        }

        // Check whether every enemy is defeated
        bool allEnemiesDead = true;

        foreach (Health enemy in enemies)
        {
            if (enemy != null && enemy.IsAlive)
            {
                allEnemiesDead = false;
                break;
            }
        }

        if (allEnemiesDead && enemies.Length > 0)
        {
            EndGame(true);
        }
    }

    void EndGame(bool playerWon)
    {
        ended = true;
        won = playerWon;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (combat != null)
            combat.enabled = false;

        if (combat != null && combat.aimCamera != null)
        {
            OrbitCamera orbit =
                combat.aimCamera.GetComponent<OrbitCamera>();

            if (orbit != null)
                orbit.enabled = false;
        }

        ThirdPersonController movement =
            playerHealth.GetComponent<ThirdPersonController>();

        if (movement != null)
            movement.enabled = false;
    }

    void OnGUI()
    {
        GUIStyle label = new GUIStyle(GUI.skin.label)
        {
            fontSize = 20,
            normal = { textColor = Color.white }
        };

        GUI.Box(new Rect(12, 12, 300, 150), "");

        if (playerHealth != null)
        {
            GUI.Label(
                new Rect(24, 20, 280, 28),
                $"Player: {playerHealth.Current:0}",
                label
            );
        }

        for (int i = 0; i < enemies.Length; i++)
        {
            if (enemies[i] != null)
            {
                GUI.Label(
                    new Rect(24, 50 + i * 28, 280, 28),
                    $"Enemy {i + 1}: {enemies[i].Current:0}",
                    label
                );
            }
        }

        GUI.Label(
            new Rect(12, Screen.height - 32, 450, 28),
            "1-4 Element | Click Attack | Shift Sprint",
            label
        );

        if (!ended)
        {
            GUI.Label(
                new Rect(Screen.width / 2f - 5,
                Screen.height / 2f - 14, 24, 28),
                "+", label
            );
            return;
        }

        Rect panel = new Rect(
            Screen.width / 2f - 150,
            Screen.height / 2f - 55,
            300, 110
        );

        GUI.Box(panel, "");

        GUI.Label(
            new Rect(panel.x + 20, panel.y + 12, 270, 32),
            won ? "Arena victory!" : "Defeated",
            label
        );

        GUI.Label(
            new Rect(panel.x + 20, panel.y + 50, 270, 32),
            "Press R to restart",
            label
        );
    }
}
