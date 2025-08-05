/*
Author: Robert Riddle
Date:8/4/2025

This code is part of a tech demo to build and test the capabilities of a behavior tree
*/
using UnityEngine;
using UnityEngine.AI;

public class PatrolBehavior
{
    // The AI character’s navigation controller.
    private NavMeshAgent agent;

    // An array of points that the agent will patrol between.
    private Transform[] patrolPoints;
    private int currentIndex = 0;
    private float waitTimer = 0f;
    private float waitDuration = 2f;

    // defines how close the agent must get to a point to be considered arrived
    public float ArrivalThreshold { get; } = 0.5f;

    public PatrolBehavior(NavMeshAgent agent, Transform[] points)
    {
        this.agent = agent;
        this.patrolPoints = points;
    }

    public NodeStatus Patrol()
    {
        // If there are no points to patrol or the agent is missing, the task fails
        if (patrolPoints.Length == 0 || agent == null) return NodeStatus.FAILURE;

        // Gets the patrol point the agent is currently heading to
        Transform target = patrolPoints[currentIndex];

        // If the agent isn’t already heading to the current patrol point, tells it to go there
        if (agent.destination != target.position)
        {
            agent.SetDestination(target.position);
            Debug.Log("Patrolling to: " + target.name);
        }

        if (!agent.pathPending && agent.remainingDistance <= ArrivalThreshold)
        {
            waitTimer += Time.deltaTime;

            // Picks a new patrol point randomly after waiting the required duration
            if (waitTimer >= waitDuration)
            {
                int previous = currentIndex;
                while (patrolPoints.Length > 1 && currentIndex == previous)
                    currentIndex = Random.Range(0, patrolPoints.Length);

                waitTimer = 0f;
                return NodeStatus.SUCCESS;
            }

            return NodeStatus.RUNNING;
        }

        return NodeStatus.RUNNING;
    }
}
