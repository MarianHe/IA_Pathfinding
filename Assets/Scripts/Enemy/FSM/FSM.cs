using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FSM
{
    [Header("References")]
    public State currentState;

    public FSM(State initialState)
    {
        currentState = initialState;
        currentState.Enter();
    }

    public void SendInput(string input)
    {

        if (currentState == null)
        {
            return;
        }

        if (currentState.ContainsInput(input))
        {
            State nextState = currentState.GetState(input);
            currentState.Exit();
            currentState = nextState;
            currentState.Enter();
        }

    }

    public void Update(float deltaTime)
    {
        if (currentState != null)
        {
            currentState.Update(deltaTime);
        }
    }

}
