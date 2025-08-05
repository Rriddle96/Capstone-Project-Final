/*
Author: Robert Riddle
Date:8/4/2025

This code is part of a tech demo to build and test the capabilities of a behavior tree
Specifically used to create a memory store an example would be targets last known location
*/


using System.Collections.Generic;


public class Blackboard
{
    private Dictionary<string, object> data = new Dictionary<string, object>();

    public void Set<T>(string key, T value)
    {
        data[key] = value;
    }

    public T Get<T>(string key)
    {
        if (data.TryGetValue(key, out object value))
            return (T)value;

        return default;
    }

    public bool Has(string key)
    {
        return data.ContainsKey(key);
    }

    public void Remove(string key)
    {
        if (data.ContainsKey(key))
        {
            data.Remove(key);
        }
    }
}
