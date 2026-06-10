using UnityEngine;

public class Ataque : MonoBehaviour
{
    public float distancia_tiro = 10f;
    

    void Update()
    {


        RaycastHit saida;
        Vector3 olharprafrente = transform.TransformDirection(Vector3.forward);
        Vector3 destino_visao = transform.position + olharprafrente * distancia_tiro;

        if (Physics.Raycast(transform.position, olharprafrente, out saida, distancia_tiro))
        {
            Debug.DrawLine(transform.position, saida.transform.position, Color.magenta);
            if(saida.collider.gameObject.tag == "Robo")
            {
                saida.collider.gameObject.GetComponent<Robo>().RecebiDano();
            }
            
        }
        else
        {
            Debug.DrawLine(transform.position, destino_visao, Color.green);
        }

    }


}
