using UnityEngine;
using UnityEngine.InputSystem;

public class SwordAttack : MonoBehaviour
{
    public Transform cam;
    public Transform sword;
    public TrailRenderer trail;
    public float range = 3f;
    public int damage = 10;
    public float cooldown = 0.5f;
    public float swingTime = 0.25f;
    public float swingAngle = 70f;
    public Vector3 tipOffset = new Vector3(0, 0, 1f);
    Inventory inv;
    float nextAttack;
    float swingT = -1f;
    Quaternion restRot;

    void Start()
    {
        inv = GetComponent<Inventory>();
        if (cam == null) cam = Camera.main.transform;

        // If the field points at a Project asset, spawn a copy on the camera
        if (sword != null && !sword.gameObject.scene.IsValid())
        {
            sword = Instantiate(sword, cam);
            sword.localPosition = new Vector3(0.4f, -0.4f, 0.8f);
            sword.localRotation = Quaternion.identity;
            foreach (var c in sword.GetComponentsInChildren<Collider>()) Destroy(c);
        }

        // Attach the trail to the sword so it moves with the swing
        if (trail != null && sword != null)
        {
            trail.transform.SetParent(sword, false);
            trail.transform.localPosition = tipOffset;   
        }

        if (sword != null) restRot = sword.localRotation;
    }

    void Update()
    {
        bool hasSword = inv.items.ContainsKey("Sword");
        if (sword != null) sword.gameObject.SetActive(hasSword);

        if (swingT >= 0f)
        {
            swingT += Time.deltaTime / swingTime;
            if (swingT >= 1f)
            {
                swingT = -1f;
                sword.localRotation = restRot;
                if (trail != null) trail.emitting = false;
            }
            else
            {
                float angle = Mathf.Sin(swingT * Mathf.PI) * swingAngle;
                sword.localRotation = restRot * Quaternion.Euler(angle, 0, 0);
            }
        }

        if (!hasSword) return;
        if (!Mouse.current.leftButton.wasPressedThisFrame) return; if (Time.time < nextAttack) return;
        nextAttack = Time.time + cooldown;
        swingT = 0f;
        if (trail != null) { trail.Clear(); trail.emitting = true; }

        if (Physics.SphereCast(cam.position, 0.4f, cam.forward, out RaycastHit hit, range, ~0, QueryTriggerInteraction.Ignore))
        {
            var enemy = hit.collider.GetComponentInParent<EnemyHealth>();
            if (enemy != null) enemy.TakeDamage(damage);

            var vase = hit.collider.GetComponentInParent<Vase>();
            if (vase != null) vase.Break();
        }
    }
}