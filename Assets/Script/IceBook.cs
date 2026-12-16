using UnityEngine;

public class IceBook : MonoBehaviour
{
    public GameObject bookPrefab;
    public Vector3 handPos = new Vector3(0.4f, -0.4f, 0.8f);
    public Vector3 handRot;
    public IceWall IceWall;

    GameObject book;

    public void Unlock()
    {
        Inventory inv = GetComponent<Inventory>();
        inv.items["Ice Book"] = 1;
        inv.Equip("Ice Book");
    }

    // Called by Inventory: show the book + ice wall casting, or hide both
    public void Show(bool on)
    {
        if (on && book == null)
        {
            book = Instantiate(bookPrefab, Camera.main.transform);
            book.transform.localPosition = handPos;
            book.transform.localRotation = Quaternion.Euler(handRot);
        }

        if (book != null) book.SetActive(on);
        if (IceWall != null) IceWall.enabled = on;
    }
}