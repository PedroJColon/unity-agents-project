using UnityEngine;
using UnityEngine.AI;

public class Agent : MonoBehaviour
{

    public NavMeshAgent agent;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(1))
        {
            Ray mousePos = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(mousePos, out var hitInfo))
            {
                agent.SetDestination(hitInfo.point);
            }
        }
    }
}
