using UnityEngine;
using UnityEngine.AI;
using System.Collections.Generic;


public class Robo : MonoBehaviour
{
    private NavMeshAgent Agente;
    public List<GameObject> ListaDeCaminhos;
    public int apontador;

     void Start()
    {
        EscolherDestino();
        Agente = GetComponent<NavMeshAgent>();
    }

     void Update()
    {
        //Da um destino para o agente
        Agente.SetDestination(
            ListaDeCaminhos[apontador].transform.position);
        //Calcula Distancia Entre Dois Pontos
        float distancia = Vector3.Distance(transform.position,
            ListaDeCaminhos[apontador].transform.position);
        if (distancia < 4)
        {
            EscolherDestino();
        }
    }

    void EscolherDestino()
    {
        apontador = Random.Range(0, ListaDeCaminhos.Count);
    }
}
