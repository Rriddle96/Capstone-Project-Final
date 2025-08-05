/*
Author: Robert Riddle
Date:8/4/2025

This code is part of a tech demo to build and test the capabilities of a behavior tree
Specifically to check the CreatureBehavior scripts ability to find the target
*/


using UnityEngine;
using UnityEngine.AI;
public class TargetMover : MonoBehaviour
{
    private NavMeshAgent agent;
    private Camera mainCamera;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        mainCamera = Camera.main;
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0)) // Left mouse click
        {
            Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            // Check if the ray hits something with a collider
            if (Physics.Raycast(ray, out hit))
            {
                // Move the agent to the point clicked
                agent.SetDestination(hit.point);
            }
        }
    }
}
