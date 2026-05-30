using UnityEngine;
using UnityEngine.AI;

public class NPCYurume : MonoBehaviour
{
    public Transform hedef; 
    private NavMeshAgent ajan;

    void Start()
    {
        ajan = GetComponent<NavMeshAgent>();
        ajan.SetDestination(hedef.position); 
    }
}