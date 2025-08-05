/*
Author: Robert Riddle
Date:8/4/2025

This code is part of a tech demo to build and test the capabilities of a behavior tree
Control node that Ticks it's children from left to right only one child must return sucsess
for the control node to be successful
*/

using System.Collections.Generic;


public class SelectorNode : Node
{
    private List<Node> children = new List<Node>();

    public SelectorNode(List<Node> children)
    {
        this.children = children;
    }

    public override NodeStatus Tick()
    {
        foreach (Node child in children)
        {
            NodeStatus status = child.Tick();

            if (status != NodeStatus.FAILURE)
                return status; // Success or Running
        }

        return NodeStatus.FAILURE;
    }
}
