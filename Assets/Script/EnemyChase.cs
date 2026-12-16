using UnityEngine;
using UnityEngine.AI;

public class EnemyChase : MonoBehaviour
{
    public float chaseRange = 12f, attackRange = 1.5f, attackCooldown = 1f;
    public int damage = 10;

    NavMeshAgent agent;
    PlayerHealth player;
    float nextAttack;

    void Awake() { agent = GetComponent<NavMeshAgent>(); }

    void Start() { player = GameObject.FindWithTag("Player").GetComponent<PlayerHealth>(); }

    void Update()
    {
        float dist = Vector3.Distance(transform.position, player.transform.position);

        if (dist <= chaseRange) agent.SetDestination(player.transform.position);
        else agent.ResetPath();

        if (dist <= attackRange && Time.time >= nextAttack)
        {
            nextAttack = Time.time + attackCooldown;
            player.TakeDamage(damage);
        }
    }
}
