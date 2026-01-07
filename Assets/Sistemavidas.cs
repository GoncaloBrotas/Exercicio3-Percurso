using UnityEngine;
using TMPro;

public class sistemavidas : MonoBehaviour
{
    public int vidas = 10;
    public float tempoInvulneravel = 1f;
    private float proximaColisao = 0f;
    
    public TextMeshProUGUI textoVidas; // Referência ao texto

    void Start()
    {
        AtualizarTextoVidas();
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("OBS") && Time.time >= proximaColisao)
        {
            vidas--;
            proximaColisao = Time.time + tempoInvulneravel;
            
            AtualizarTextoVidas();
            Debug.Log("Perdeu uma vida! Vidas restantes: " + vidas);

            if (vidas <= 0)
            {
                Morrer();
            }
        }
    }

    void AtualizarTextoVidas()
    {
        if (textoVidas != null)
        {
            textoVidas.text = "Vidas: " + vidas;
        }
    }

    void Morrer()
    {
        Debug.Log("Game Over!");
        if (textoVidas != null)
        {
            textoVidas.text = "GAME OVER!";
        }
        
        // Opcional: Destruir o jogador após 2 segundos
        Destroy(gameObject, 2f);
    }
}