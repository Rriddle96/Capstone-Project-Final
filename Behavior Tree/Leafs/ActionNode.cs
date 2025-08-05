/*
Author: Robert Riddle
Date:8/4/2025

This code is part of a tech demo to build and test the capabilities of a behavior tree
performs some action, returns any NodeStatus
*/

public class ActionNode : Node
{
    private System.Func<NodeStatus> action;

    public ActionNode(System.Func<NodeStatus> action)
    {
        this.action = action;
    }

    public override NodeStatus Tick()
    {
        return action();
    }
}
