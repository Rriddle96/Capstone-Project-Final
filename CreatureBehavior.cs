/*
Author: Robert Riddle
Date:8/4/2025

This code is part of a tech demo to build and test the capabilities of a behavior tree
The main file that the Object in the game will use to simulate behavior
*/

using UnityEngine;
using UnityEngine.AI;

public class CreatureBehavior : MonoBehaviour
{
    public Transform[] patrolPoints;
    public Transform placeableTarget;
    public float sightRange = 10f;
    public float fieldOfView = 90f;

    private NavMeshAgent agent;
    private BehaviorTree Btree;
    private Blackboard blackboard;

    private PatrolBehavior patrolBehavior;
    private ChaseBehavior chaseBehavior;
    private SightChecker sightChecker;

    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        blackboard = new Blackboard();

        patrolBehavior = new PatrolBehavior(agent, patrolPoints);
        chaseBehavior = new ChaseBehavior(agent, placeableTarget, blackboard);
        sightChecker = new SightChecker(transform, placeableTarget, sightRange, fieldOfView);

        Btree = new BehaviorTree(
            new SelectorNode(new System.Collections.Generic.List<Node>
            {
                new SequenceNode(new System.Collections.Generic.List<Node>
                {
                    new ConditionNode(sightChecker.CanSeeTarget),
                    new ActionNode(chaseBehavior.ChaseTarget)
                }),
                new SequenceNode(new System.Collections.Generic.List<Node>
                {
                    // Investigates Last Known Position
                    new ActionNode(() => GoToLastKnownPosition()),
                }),

                // If all else fails, patrol
                new ActionNode(patrolBehavior.Patrol)
            })
        );
    }

    private void Update()
    {
        Btree.Tick();
    }

    private NodeStatus GoToLastKnownPosition()
    {
        if (!blackboard.Has("LastKnownPosition")) return NodeStatus.FAILURE;

        // Moves to Last Position
        Vector3 lastPos = blackboard.Get<Vector3>("LastKnownPosition");

        if (agent.destination != lastPos)
        {
            agent.SetDestination(lastPos);
            Debug.Log("Going to last known position.");
        }

        // Check if the target is now visible again If still not visible returns to patrolling
        if (!agent.pathPending && agent.remainingDistance <= patrolBehavior.ArrivalThreshold)
        {
            if (sightChecker.CanSeeTarget())
            {
                Debug.Log("Target found again!");
                return NodeStatus.SUCCESS;
            }

            Debug.Log("Target not found. Returning to patrol.");
            blackboard.Remove("LastKnownPosition");
            return NodeStatus.SUCCESS;
        }

        return NodeStatus.RUNNING;
    }
}
