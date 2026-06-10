using UnityEngine;
using UnityEngine.AI;
using System.Collections.Generic;


public class Robo : MonoBehaviour
{
    private NavMeshAgent Agente;
    public List<GameObject> ListaDeCaminhos;
    public GameObject DestinoInimigo;
    public int apontador;
    public  enum Estados { Ronda, Perseguir };
    public Estados MeuEstado;

    public int vida = 10;


     void Start()
    {
        MeuEstado = Estados.Ronda;
        EscolherDestino();
        Agente = GetComponent<NavMeshAgent>();
    }

     void Update()
    {
        if(MeuEstado == Estados.Ronda)
        {
            FazerRonda();
        }
        if(MeuEstado == Estados.Perseguir)
        {
            if (DestinoInimigo == null)
            {
                
                MeuEstado = Estados.Ronda;
                EscolherDestino();
               
            }
            PerseguirInimigo();
        }
    }

    void FazerRonda()
    {
        Agente.speed = 20;
        //Da um destino para o agente
        Agente.SetDestination(
            ListaDeCaminhos[apontador].transform.position);
        //Calcula Distancia Entre Dois Pontos
        float distancia = Vector3.Distance(transform.position,
            ListaDeCaminhos[apontador].transform.position);
        if (distancia < 6)
        {
            EscolherDestino();
        }

    }

    public void PerseguirInimigo()
    {

        if (DestinoInimigo != null)
        {
            Agente.speed = 30;
            MeuEstado = Estados.Perseguir;
            Agente.SetDestination(DestinoInimigo.transform.position);
            transform.LookAt(DestinoInimigo.transform.position);
        }
    }

    void EscolherDestino()
    {
        apontador = Random.Range(0, ListaDeCaminhos.Count);
    }


    public void RecebiDano()
    {
        vida--;
        if(vida <= 0)
        {
            Destroy(this.gameObject);
        }
    }

}
