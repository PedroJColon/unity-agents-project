using TMPro;
using UnityEngine;
using UnityEngine.AI;

public class Agent : MonoBehaviour
{

    public NavMeshAgent agent;
    public TextMeshPro state;
    public bool objectiveReached = false;

    public void MoveAgent(Vector3 pos)
    {
        agent.SetDestination(pos);
        state.text = "Moving";
    }

    public void IsObjectiveReached()
    {
        float distance = agent.remainingDistance;
        if (distance != Mathf.Infinity && agent.pathStatus == NavMeshPathStatus.PathComplete && agent.remainingDistance == 0 )
        {
            state.text = "Idle";
            objectiveReached = true;
            return;
        }

        objectiveReached = false;
    }

    // Update is called once per frame
    void Update()
    {

    }
}
