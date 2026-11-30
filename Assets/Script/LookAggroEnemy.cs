using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class LookAggroEnemy : MonoBehaviour
{
    public Transform player;          // player root
    public Camera playerCam;          // first-person camera
    public float viewAngle = 30f;     // how centered you must look (degrees)
    public float maxSightDistance = 40f;
    public bool stayAggro = true;     // false = only chases while you're looking
    public float attackRange = 2f;
    public float attackCooldown = 1f;
    public int damage = 10;
    public LayerMask sightBlockers = ~0; // walls etc. (include enemy + player layers is fine)

    NavMeshAgent agent;
    bool aggro;
    float nextAttack;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        if (playerCam == null) playerCam = Camera.main;
    }

    void Update()
    {
        bool looked = IsPlayerLookingAtMe();

        if (looked) { aggro = true; }
        else if (!stayAggro) aggro = false;

        if (!aggro)
        {
            agent.ResetPath();
            return;
        }

        float dist = Vector3.Distance(transform.position, player.position);

        if (dist > attackRange)
        {
            agent.isStopped = false;
            agent.SetDestination(player.position);
        }
        else
        {
            agent.isStopped = true;
            transform.LookAt(new Vector3(player.position.x, transform.position.y, player.position.z));

            if (Time.time >= nextAttack)
            {
                nextAttack = Time.time + attackCooldown;
                Attack();
            }
        }
    }

    bool IsPlayerLookingAtMe()
    {
        Vector3 camPos = playerCam.transform.position;
        Vector3 targetPos = transform.position + Vector3.up * 1f;
        Vector3 dir = targetPos - camPos;

        if (dir.magnitude > maxSightDistance)
        {
            return false;
        }

        float angle = Vector3.Angle(playerCam.transform.forward, dir);
        if (angle > viewAngle)
        {
            return false;
        }

        if (Physics.Raycast(camPos, dir.normalized, out RaycastHit hit, maxSightDistance, sightBlockers))
        {
            return hit.transform == transform || hit.transform.IsChildOf(transform);
        }

        return false;
    }

    void Attack()
    {
        Debug.Log("Enemy attacks!");
        player.GetComponent<PlayerHealth>()?.TakeDamage(damage);
    }
}