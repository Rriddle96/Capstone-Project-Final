/*
Author: Robert Riddle
Date:8/4/2025

This code is part of a tech demo to build and test the capabilities of a behavior tree
BehaviorTree class is the core engine of the behavior tree system. It defines how the 
AI behavior is initiated and updated by managing the execution of a root node.
*/

public class BehaviorTree
{

    private Node root;
    public BehaviorTree(Node root) { this.root = root; }
    public void Tick() => root.Tick();
}
