/*
Author: Robert Riddle
Date:8/4/2025

This code is part of a tech demo to build and test the capabilities of a behavior tree
abstract class called Node, which acts as the base or parent class for all nodes in your behavior tree
Tick() method is what the behavior tree engine calls every frame (or on demand) 
to process the node and get a result.
*/

public abstract class Node
{
    public abstract NodeStatus Tick();
}
