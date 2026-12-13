using NUnit.Framework;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class AgentController : MonoBehaviour
{

    public List<GameObject> objectives = new();

    public List<Agent> agents = new();


    public Menu menu;

    int isCompletedIndex = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for (int i = 0; i < agents.Count; i++)
        {
            Vector3 objectivePos = objectives[Random.Range(0, objectives.Count)].transform.position;
            agents[i].MoveAgent(objectivePos);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (!menu.isPaused)
        {
            for (int i = 0; i < agents.Count; i++)
            {
                agents[i].IsObjectiveReached();
                if (agents[i].objectiveReached)
                {
                    // Reroute to different objective
                    Vector3 objectivePos = objectives[Random.Range(0, objectives.Count)].transform.position;
                    agents[i].MoveAgent(objectivePos);
                }
            }
        }
        else
        {
            for (int i = 0; i < agents.Count; i++)
            {
                agents[i].state.text = "Idle";
            }
        }
    }
}