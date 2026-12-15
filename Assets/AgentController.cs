using NUnit.Framework;
using System.Collections.Generic;
using System.Threading;
using UnityEditor;
using UnityEngine;

public class AgentController : MonoBehaviour
{
    [SerializeField]
    GameObject[] objectives;
    [SerializeField]
    Agent[] agents;

    float waitAgentTimer = 0f;
    float maxWaitTiemr = 3f;


    public Menu menu;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Instead of setting up the GameObject objectives manually, instead find GameObject objectives with Tag of Finish to do so progamtically
        // Regardless of how many are added within the scene
        objectives = GameObject.FindGameObjectsWithTag("Finish");

        // Likewise, this applies also to our Agents as well
        agents = GameObject.FindObjectsByType<Agent>();

        // Since the game starts paused, set up the agents to start moving to randomly assigned objective
        for (int i = 0; i < agents.Length; i++)
        {
            agents[i].MoveAgent(RandomObjectiveRange());
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (!menu.isPaused)
        {
            for (int i = 0; i < agents.Length; i++)
            {
                if (agents[i].State == "Paused")
                {
                    agents[i].State = "Moving";
                    agents[i].DisplayState(agents[i].State);
                }

                if (agents[i].IsObjectiveReached())
                {
                    // Reroute to different objective
                    if (waitAgentTimer <  maxWaitTiemr)
                    {
                        waitAgentTimer += Time.deltaTime;
                        agents[i].State = "Re-routing";
                        agents[i].DisplayState(agents[i].State);
                    }
                    else
                    {
                        agents[i].MoveAgent(RandomObjectiveRange());
                        agents[i].State = "Moving";
                        agents[i].DisplayState(agents[i].State);
                        waitAgentTimer = 0f;
                    }
                }
            }
        }
        else
        {
            for (int i = 0; i < agents.Length; i++)
            {
                agents[i].State = "Paused";
                agents[i].DisplayState(agents[i].State);
            }
        }
    }

    Vector3 RandomObjectiveRange()
    {
        return objectives[Random.Range(0, objectives.Length)].transform.position;
    }
}