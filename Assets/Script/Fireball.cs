using UnityEngine;
using UnityEngine.AI;

public class Fireball : MonoBehaviour
{
    public float speed = 15f;
    public float knockback = 3f;
    public int damage = 25;

    void Start() { Destroy(gameObject, 4f); }

    void Update() { transform.Translate(Vector3.forward * speed * Time.deltaTime); }

    void OnTriggerEnter(Collider other)
    {
        if (other.isTrigger || other.CompareTag("Player")) return;

        var enemy = other.GetComponentInParent<EnemyHealth>();
        if (enemy != null)
        {
            Vector3 dir = enemy.transform.position - transform.position;
            dir.y = 0;

            var agent = enemy.GetComponent<NavMeshAgent>();
            if (agent != null) agent.Move(dir.normalized * knockback);

            enemy.TakeDamage(damage);
        }

        var vase = other.GetComponentInParent<Vase>();
        if (vase != null) vase.Break();

        Destroy(gameObject);
    }
}