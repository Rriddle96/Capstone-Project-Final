/*
Author: Robert Riddle
Date:8/4/2025

This code is part of a tech demo to build and test the capabilities of a behavior tree
*/

using UnityEngine;

public class SightChecker
{
    // The AI or character trying to see
    private Transform observer;

    // The object (like the player) that might be seen
    private Transform target;

    // How far the observer can see
    private float range;

    // Field of View angle in degrees (like 90 for a 90° cone)
    private float fov;

    // initializes the SightChecker
    public SightChecker(Transform observer, Transform target, float range, float fov)
    {
        this.observer = observer;
        this.target = target;
        this.range = range;
        this.fov = fov;
    }

    public bool CanSeeTarget()
    {
        // Check if target exists
        if (target == null) return false;

        // Calculate the direction vector from observer to target and check if it's within sight range
        Vector3 dir = target.position - observer.position;
        if (dir.magnitude > range) return false;

        // Checks Field of View
        float angle = Vector3.Angle(observer.forward, dir.normalized);
        if (angle > fov * 0.5f) return false;

        //raycast is used to simulate a line of sight.
        Ray ray = new Ray(observer.position + Vector3.up, dir.normalized);
        Debug.DrawRay(ray.origin, ray.direction * 10f, Color.red);
        if (Physics.Raycast(ray, out RaycastHit hit, range))
        {
            if (hit.transform == target)
            {
                Debug.Log("Target visible.");
                return true;
            }
        }

        return false;
    }
    
    
}
