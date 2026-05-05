using UnityEngine;

public class Visao : MonoBehaviour
{
    
    public float distancia_visao = 100f;
    
    void Update()
    {
        
        
        RaycastHit saida;
        Vector3 olharprafrente = transform.TransformDirection(Vector3.forward)*distancia_visao;

        if (Physics.Raycast(transform.position, olharprafrente, out saida, distancia_visao))
        {
            Debug.DrawLine(transform.position, olharprafrente, Color.magenta);
            
        }
        else
        {
            Debug.DrawLine(transform.position, olharprafrente, Color.green);
        }

    }
}
