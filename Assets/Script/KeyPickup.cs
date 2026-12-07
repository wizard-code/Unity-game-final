using UnityEngine;

public class KeyPickup : MonoBehaviour
{
    public string itemName = "Key";

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        FindFirstObjectByType<Inventory>().AddItem(itemName);
        Destroy(gameObject);
    }
}