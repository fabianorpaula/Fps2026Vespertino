using UnityEngine;
using UnityEngine.AI;

public class Robo : MonoBehaviour
{
    private NavMeshAgent Agente;
    public GameObject ListaDeCaminhos;


     void Start()
    {
        Agente = GetComponent<NavMeshAgent>();
    }

     void Update()
    {
        Agente.SetDestination(ListaDeCaminhos.transform.position);
    }
}
