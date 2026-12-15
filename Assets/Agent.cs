using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.AI;

public class Agent : MonoBehaviour
{
    public NavMeshAgent agent;
    [SerializeField]
    TextMeshPro textState;

    public string State
    {
        get;
        set;
    }


    public void DisplayState(string stateToDisplay)
    {
        textState.text = stateToDisplay;
    }


    public void MoveAgent(Vector3 pos)
    {
        agent.SetDestination(pos);
        textState.text = State;
    }

    public bool IsObjectiveReached()
    {
        float distance = agent.remainingDistance;
        if (distance != Mathf.Infinity && agent.pathStatus == NavMeshPathStatus.PathComplete && agent.remainingDistance == 0 )
        {
            return true;
        }

        return false;
    }

    // Update is called once per frame
    void Update()
    {

    }
}
