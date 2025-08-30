using System.Collections;
using UnityEngine;

public class EnemyBrain : MonoBehaviour
{
    [SerializeField] private string initState;
    [SerializeField] private FSMState[] states;

    public Transform player;
    public FSMState currentState { get; set; }

    private void Start()
    {
        ChangeState(initState); 
    }
    private void Update()
    {
        if(currentState == null)
        {
            return;
        }
        currentState.UpdateState(this);
    }

    public void ChangeState(string newStateID)
    {
        FSMState newState = GetState(newStateID);
        if(newState == null)
        {
            return;
        }
        currentState = newState;
    }
    private FSMState GetState(string newStateID)
    {
        for(int i = 0; i < states.Length; i++)
        {
            if (states[i].ID == newStateID)
            {
                return states[i];
            }       
        }
        return null;

    }
}
