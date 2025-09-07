using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class State
{
    [Header("Dictionary")]
    Dictionary<string, State> transitions = new Dictionary<string, State>();

    public void AddTransition(string input, State state)
    {
        if (!transitions.ContainsKey(input))
        {
            transitions.Add(input, state);
        }
    }

    public State GetState(string input)
    {
        return transitions[input];
    }

    public bool ContainsInput(string input)
    {
        return transitions.ContainsKey(input);
    }

    public void Enter()
    {
        OnEnter();
    }

    public void Exit()
    {
        OnExit();
    }

    public void Update(float deltaTime)
    {
        OnUpdate(deltaTime);
    }

    protected abstract void OnEnter();
    protected abstract void OnExit();
    protected abstract void OnUpdate(float deltaTime);

}
