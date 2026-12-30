using UnityEngine;

public class AetherCrystalPickup : MonoBehaviour
{
    public static int Count { get; private set; }

    [RuntimeInitializeOnLoadMethod]
    private static void LoadCount()
    {
        Count = PlayerPrefs.GetInt("AetherCount", 0);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Count++;

            PlayerPrefs.SetInt("AetherCount", Count);
            PlayerPrefs.Save();

            Debug.Log("Aether Collected: " + Count);
            gameObject.SetActive(false);
        }
    }
}