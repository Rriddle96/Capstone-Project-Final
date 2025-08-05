/*
Author: Robert Riddle
Date:8/4/2025

This code is part of a tech demo to build and test the capabilities of a behavior tree
Control node that Ticks it's children from left to right and all children must return sucsess
for the control node to be successful
*/


using System.Collections.Generic;

public class SequenceNode : Node
{
    private List<Node> children = new List<Node>();

    public SequenceNode(List<Node> children)
    {
        this.children = children;
    }

    public override NodeStatus Tick()
    {
        foreach (Node child in children)
        {
            NodeStatus status = child.Tick();

            if (status != NodeStatus.SUCCESS)
                return status; // Return Running or Failure immediately
        }

        return NodeStatus.SUCCESS; // All succeeded
    }
}
