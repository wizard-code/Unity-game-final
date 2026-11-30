using UnityEngine;
using UnityEngine.AI;

public class PetFollow : MonoBehaviour
{
    public Transform player;
    public float followDistance = 3f;   // starts moving when farther than this
    public float teleportDistance = 30f; // snaps to you if it gets left behind

    NavMeshAgent agent;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.stoppingDistance = 2f;
        if (player == null)
            player = GameObject.FindWithTag("Player").transform;
    }

    void Update()
    {
        float dist = Vector3.Distance(transform.position, player.position);

        if (dist > teleportDistance)
        {
            agent.Warp(player.position - player.forward * 2f);
            return;
        }

        if (dist > followDistance)
        {
            agent.isStopped = false;
            agent.SetDestination(player.position);
        }
        else
        {
            agent.isStopped = true;
        }
    }
}