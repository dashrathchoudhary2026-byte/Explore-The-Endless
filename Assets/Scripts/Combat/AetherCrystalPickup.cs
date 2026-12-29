
using UnityEngine;

public class AetherCrystalPickup : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

   

    public static int Count {get; private set;}
    
    
    [RuntimeInitializeOnLoadMethod]
    public static void LoadCount()
    {
        Count = PlayerPrefs.GetInt("AetherCount", 0);
    }
    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            Count++;

            Debug.Log("Aether Collected: " + Count);
            gameObject.SetActive(false);
   }
    }
}
