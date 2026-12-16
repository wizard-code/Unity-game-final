using UnityEngine;

public class FireballBook : MonoBehaviour
{
    public GameObject bookPrefab;
    public Vector3 handPos = new Vector3(0.4f, -0.4f, 0.8f);
    public Vector3 handRot;
    public ClickDetector clickDetector;

    GameObject book;

    public void Unlock()
    {
        Inventory inv = GetComponent<Inventory>();
        inv.items["Fireball Book"] = 1;
        inv.Equip("Fireball Book");
    }

    // Called by Inventory: show the book + fireball casting, or hide both
    public void Show(bool on)
    {
        if (on && book == null)
        {
            book = Instantiate(bookPrefab, Camera.main.transform);
            book.transform.localPosition = handPos;
            book.transform.localRotation = Quaternion.Euler(handRot);
        }

        if (book != null) book.SetActive(on);
        clickDetector.enabled = on;
    }
}