using UnityEngine;

public class AtherCounter : MonoBehaviour
{
    private void OnGUI()
    {
        GUI.Label(
            new Rect(20,100,250,30),
            "Aether Crystal: " + AetherCrystalPickup.Count
        );
    }   
}
