
/*
Author: Robert Riddle
Date:8/4/2025

This code is part of a tech demo to build and test the capabilities of a behavior tree
*/

using UnityEngine;
using UnityEngine.AI;

public class ChaseBehavior
{
    private NavMeshAgent agent;
    private Transform target;
    private Blackboard blackboard;

    // Sets up the chase behavior by assigning the agent, the target to chase
    public ChaseBehavior(NavMeshAgent agent, Transform target, Blackboard blackboard)
    {
        this.agent = agent;
        this.target = target;
        this.blackboard = blackboard;
    }

    public NodeStatus ChaseTarget()
    {
        // If either the target or agent is missing and chasing is not possible, it immediately fails
        if (target == null || agent == null) return NodeStatus.FAILURE;

        // Store Last Known Position
        Vector3 position = target.position;
        blackboard.Set("LastKnownPosition", position);

        // Tries to calculate a path from the agent to the target
        NavMeshPath path = new NavMeshPath();
        if (agent.CalculatePath(position, path) && path.status == NavMeshPathStatus.PathComplete)
        {   
            // If the path is valid, it sets the agent’s destination to the target’s current position.
            agent.SetDestination(position);
            Debug.Log("Chasing target.");
            return NodeStatus.RUNNING;
        }

        Debug.Log("Target unreachable. Stored position.");
        return NodeStatus.FAILURE;
    }
}
