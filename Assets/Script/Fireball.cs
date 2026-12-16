using UnityEngine;
using UnityEngine.AI;

// Prefab needs a trigger Collider (Is Trigger ticked); the Rigidbody is added here if missing
public class Fireball : MonoBehaviour
{
    public float speed = 15f, knockback = 3f;
    public int damage = 25;

    Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        if (rb == null) rb = gameObject.AddComponent<Rigidbody>();
        rb.useGravity = false;
    }

    void Start()
    {
        rb.linearVelocity = transform.forward * speed;
        Destroy(gameObject, 4f);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.isTrigger || other.CompareTag("Player")) return;

        EnemyHealth enemy = other.GetComponentInParent<EnemyHealth>();
        if (enemy != null)
        {
            Vector3 dir = enemy.transform.position - transform.position;
            dir.y = 0;
            enemy.GetComponent<NavMeshAgent>().Move(dir.normalized * knockback);
            enemy.TakeDamage(damage);
        }

        Vase vase = other.GetComponentInParent<Vase>();
        if (vase != null) vase.Break();

        Destroy(gameObject);
    }
}