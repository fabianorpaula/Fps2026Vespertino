using UnityEngine;

public class Visao : MonoBehaviour
{
    
    public float distancia_visao = 10f;
    public Robo meuRobo;
    
    void Update()
    {
        
        
        RaycastHit saida;
        Vector3 olharprafrente = transform.TransformDirection(Vector3.forward);
        Vector3 destino_visao = transform.position + olharprafrente*distancia_visao;

        if (Physics.Raycast(transform.position, olharprafrente, out saida, distancia_visao))
        {
            Debug.DrawLine(transform.position, saida.transform.position, Color.magenta);
            if (saida.collider.gameObject.tag == "Robo")
            {
                meuRobo.DestinoInimigo = saida.collider.gameObject;
                meuRobo.PerseguirInimigo();
            }
        }
        else
        {
            Debug.DrawLine(transform.position, destino_visao, Color.green);
        }

    }
}
