using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class AgentController : MonoBehaviour
{

    public List<GameObject> objectives;

    public List<Agent> agents;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        for (int i = 0; i < agents.Count; i++)
        {
            agents[i].MoveAgent(objectives[i].transform.position);
        }
    }
}
