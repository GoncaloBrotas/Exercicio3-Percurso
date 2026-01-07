using UnityEngine;

public class Seguir_jogador : MonoBehaviour
{
    public Transform jogador;         
    public Vector3 distancia;        

    void Start()
    {
        distancia = new Vector3(0, 3, -6);
    }

    void Update()
    {
        transform.position = jogador.position + distancia;
    }
}