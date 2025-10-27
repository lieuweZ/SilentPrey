using UnityEngine;
using UnityEngine.AI;

// This makes sure the GameObject has automatically a NavMeshAgent component added when this script is added.
[RequireComponent(typeof(NavMeshAgent))]
public class BossAIPatrol : MonoBehaviour
{
    public NavMeshAgent agent;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    // Update is called once per frame
    void Update()
    {

    }
}
