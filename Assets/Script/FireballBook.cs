using UnityEngine;
using UnityEngine.InputSystem;

public class FireballBook : MonoBehaviour
{
    public GameObject fireballPrefab;
    public GameObject bookPrefab;
    public Vector3 handPos = new Vector3(0.4f, -0.4f, 0.8f);
    public Vector3 handRot;
    public float fixedZ = 5f;
    public GameObject raycastPrefab;
    public LayerMask groundMask;

    const string BookName = "Fireball Book";
    Inventory inv;
    SwordAttack swordAttack;
    GameObject book;
    bool equipped;

    void Start()
    {
        inv = GetComponent<Inventory>();
        swordAttack = GetComponent<SwordAttack>();
    }

    public void Unlock()
    {
        inv.items[BookName] = 1;
        Equip(true);
    }

    void Update()
    {
        if (DialogBox.IsOpen || !inv.items.ContainsKey(BookName)) return;

        if (Keyboard.current.digit1Key.wasPressedThisFrame) Equip(false);
        if (Keyboard.current.digit2Key.wasPressedThisFrame) Equip(true);
        if (!equipped) return;

        Camera cam = Camera.main;
        Vector2 mouse = Mouse.current.position.ReadValue();

        // Fixed-Z: left click
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Vector3 pos = cam.ScreenToWorldPoint(new Vector3(mouse.x, mouse.y, fixedZ));
            Instantiate(fireballPrefab, pos, cam.transform.rotation);
        }

        // Raycast + LayerMask: right click
        if (Mouse.current.rightButton.wasPressedThisFrame)
        {
            if (Physics.Raycast(cam.ScreenPointToRay(mouse), out RaycastHit hit, 100f, groundMask))
                Instantiate(raycastPrefab, hit.point, Quaternion.identity);
        }
    }

    void Equip(bool on)
    {
        equipped = on;
        if (on && book == null) book = Instantiate(bookPrefab, Camera.main.transform);

        if (book != null)
        {
            book.transform.localPosition = handPos;
            book.transform.localRotation = Quaternion.Euler(handRot);
            book.SetActive(on);
        }

        swordAttack.enabled = !on;
        if (swordAttack.sword != null) swordAttack.sword.gameObject.SetActive(!on);
    }
}