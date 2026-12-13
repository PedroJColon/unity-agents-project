using UnityEngine;
using UnityEngine.AI;

public class Agent : MonoBehaviour
{

    public NavMeshAgent agent;
    public GameObject obj;

    public void MoveAgent(Vector3 pos)
    {
        agent.SetDestination(pos);
    }

    // Update is called once per frame
    void Update()
    {
        //agent.SetDestination(obj.transform.position);

        //if (Input.GetMouseButtonDown(1))
        //{
        //    Ray mousePos = Camera.main.ScreenPointToRay(Input.mousePosition);
        //    if (Physics.Raycast(mousePos, out var hitInfo))
        //    {
        //        agent.SetDestination(hitInfo.point);
        //    }
        //}
    }
}
