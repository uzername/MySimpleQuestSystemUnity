
using System;
using System.Collections.Generic;

/// <summary>
/// component of quest as element of finite state machine
/// </summary>
public class MyQuestState
{
    public int startState;
    public int endState;
    public Action performOnTransmission;
}
/// <summary>
/// quest as finite state machine with all the states
/// </summary>
public class MyQuestSystem 
{
    private List<MyQuestState> questStates = new List<MyQuestState>();
    public int CurrentQuestState { 
        get; 
        private set; 
    }
    /// <summary>
    /// register new quest state in list of quest states. If entry with that start and end state exist then it will be replaced
    /// </summary>
    /// <param name="in_State"></param>
    public void addQuestState(MyQuestState in_State)
    {
        // check if this state exists
       int targetIndx= questStates.FindIndex((MyQuestState currentState) => { return ((currentState.startState == in_State.startState) && (currentState.endState == in_State.endState)); });
        if (targetIndx!=-1)  {
            questStates[targetIndx] = in_State;
        } else {
            questStates.Add(in_State);
        }
    }
    public bool PropagateToState(int targetState)
    {
        // find index of quest rule that corresponds to current state and target state
        int ruleIndex = questStates.FindIndex((MyQuestState match) => { return ((match.startState == this.CurrentQuestState) && (match.endState == targetState)); });
        if (ruleIndex!=-1)
        {
            CurrentQuestState = questStates[ruleIndex].endState;
            questStates[ruleIndex].performOnTransmission?.Invoke();
            return true;
        }
        else
        {
             return false;
        }
    }
}
