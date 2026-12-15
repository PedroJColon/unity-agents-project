using TMPro;
using UnityEngine;
using UnityEngine.AI;

public class Agent : MonoBehaviour
{
    public NavMeshAgent agent;
    public TextMeshPro state;

    public void MoveAgent(Vector3 pos)
    {
        agent.SetDestination(pos);
        state.text = "Moving";
    }

    public bool IsObjectiveReached()
    {
        float distance = agent.remainingDistance;
        if (distance != Mathf.Infinity && agent.pathStatus == NavMeshPathStatus.PathComplete && agent.remainingDistance == 0 )
        {
            state.text = "Completed";
            return true;
        }

        return false;
    }

    // Update is called once per frame
    void Update()
    {

    }
}
