using UnityEngine;

public class KeyPickup : MonoBehaviour
{
    public string itemName = "Key";
    public float spinSpeed = 90f;

    void Update() { transform.Rotate(0, spinSpeed * Time.deltaTime, 0); }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        other.GetComponent<Inventory>().AddItem(itemName);
        Destroy(gameObject);
    }
}