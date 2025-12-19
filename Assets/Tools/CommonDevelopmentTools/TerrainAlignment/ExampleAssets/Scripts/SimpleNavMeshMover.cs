using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace HeneGames.CommonDevelopmentTools.Examples
{
    [RequireComponent(typeof(NavMeshAgent))]
    public class SimpleNavMeshMover : MonoBehaviour
    {
        private Vector3 startPosition;
        private NavMeshAgent agent;

        private void Start()
        {
            agent = GetComponent<NavMeshAgent>();

            startPosition = transform.position;
        }

        private void Update()
        {
            if(agent.isOnNavMesh && agent.remainingDistance <= agent.stoppingDistance && !agent.pathPending)
            {
                Vector3 randomPos = Random.insideUnitSphere * 20f;
                NavMeshHit navHit;
                NavMesh.SamplePosition(startPosition + randomPos, out navHit, 20f, NavMesh.AllAreas);

                agent.SetDestination(navHit.position);
            }
        }
    }
}