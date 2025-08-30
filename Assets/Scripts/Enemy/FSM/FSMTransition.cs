using System;
using System.Collections;
using UnityEngine;

[Serializable]
public class FSMTransition
{
    public FSMDecision decision;
    public string TrueState;
    public string FalseState;   

}
