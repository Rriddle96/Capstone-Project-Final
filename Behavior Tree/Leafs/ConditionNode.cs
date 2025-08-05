/*
Author: Robert Riddle
Date:8/4/2025

This code is part of a tech demo to build and test the capabilities of a behavior tree
evaluates a condition (a function that returns true or false) and returns a status 
(SUCCESS or FAILURE) based on the result.
*/

public class ConditionNode : Node
{
    private System.Func<bool> condition;

    public ConditionNode(System.Func<bool> condition)
    {
        this.condition = condition;
    }

    public override NodeStatus Tick()
    {
        return condition() ? NodeStatus.SUCCESS : NodeStatus.FAILURE;
    }
}
