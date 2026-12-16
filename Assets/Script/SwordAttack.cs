using UnityEngine;
using UnityEngine.InputSystem;

public class SwordAttack : MonoBehaviour
{
    public Transform sword;   // drag the sword PREFAB from the Project panel
    public float range = 3f, cooldown = 0.5f, swingTime = 0.25f, swingAngle = 70f;
    public int damage = 10;

    Transform cam;
    Inventory inv;
    float nextAttack;
    float swingT = -1f;   // -1 = not swinging

    void Awake()
    {
        inv = GetComponent<Inventory>();
        cam = Camera.main.transform;
    }

    void Start()
    {
        sword = Instantiate(sword, cam);   // hold a copy on the camera
        sword.localPosition = new Vector3(0.4f, -0.4f, 0.8f);
        sword.localRotation = Quaternion.identity;
        foreach (Collider c in sword.GetComponentsInChildren<Collider>()) Destroy(c);
    }

    void Update()
    {
        bool hasSword = inv.items.ContainsKey("Sword");
        sword.gameObject.SetActive(hasSword);

        if (swingT >= 0f)   // swing animation: tilt down and back
        {
            swingT = Mathf.Min(swingT + Time.deltaTime / swingTime, 1f);
            sword.localRotation = Quaternion.Euler(Mathf.Sin(swingT * Mathf.PI) * swingAngle, 0, 0);
            if (swingT >= 1f) swingT = -1f;
        }

        if (!hasSword || !Mouse.current.leftButton.wasPressedThisFrame || Time.time < nextAttack) return;

        nextAttack = Time.time + cooldown;
        swingT = 0f;

        if (Physics.Raycast(cam.position, cam.forward, out RaycastHit hit, range, ~0, QueryTriggerInteraction.Ignore))
        {
            EnemyHealth enemy = hit.collider.GetComponentInParent<EnemyHealth>();
            if (enemy != null) enemy.TakeDamage(damage);

            Vase vase = hit.collider.GetComponentInParent<Vase>();
            if (vase != null) vase.Break();
        }
    }
}