using UnityEngine;
using UnityEngine.AI;
using System.Collections.Generic;

public class RandomWaypointMovement : MonoBehaviour
{
    [SerializeField] private List<Transform> waypoints;
    [SerializeField] private Vector2 waitTimeRange = new Vector2(1f, 5f);
    
    private NavMeshAgent agent;
    private float waitTimer;
    private bool isWaiting;
    private int currentWaypointIndex;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.updateRotation = false; // Отключаем 3D-поворот
        agent.updateUpAxis = false;   // Игнорируем ось Z
        SetRandomDestination();
    }

    void Update()
    {
        
        if (isWaiting)
        {
            waitTimer -= Time.deltaTime;
            if (waitTimer <= 0)
            {
                isWaiting = false;
                SetRandomDestination();
            }
        }
        else if (!agent.pathPending && agent.remainingDistance < 0.1f)
        {
            StartWaiting();
        }
    }

    void SetRandomDestination()
    {
        if (waypoints.Count == 0) return;
        
        currentWaypointIndex = Random.Range(0, waypoints.Count);
        agent.SetDestination(waypoints[currentWaypointIndex].position);
    }

    void StartWaiting()
    {
        isWaiting = true;
        waitTimer = Random.Range(waitTimeRange.x, waitTimeRange.y);
    }

    // Для отладки: рисуем линию к текущей цели
    void OnDrawGizmos()
    {
        if (agent != null && agent.hasPath)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawLine(transform.position, agent.destination);
        }
    }
    
}