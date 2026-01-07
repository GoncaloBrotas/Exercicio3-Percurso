using UnityEngine;
using TMPro;

public class sistemadinheiro : MonoBehaviour
{
    public int dinheiro = 0;
    public int valorMoeda = 10;
    public TextMeshProUGUI textoDinheiro;
    
    public AudioClip somMoeda; // Som quando pega moeda
    private AudioSource audioSource;

    void Start()
    {
        AtualizarTextoDinheiro();
        
        // Criar AudioSource para efeitos sonoros
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0; // Som 2D
    }

    void OnTriggerEnter(Collider other)
    {
        // Verifica se atravessou uma moeda
        if (other.gameObject.tag == "Moeda")
        {
            dinheiro += valorMoeda;
            AtualizarTextoDinheiro();
            
            // Tocar som da moeda
            if (somMoeda != null && audioSource != null)
            {
                audioSource.PlayOneShot(somMoeda);
            }
            
            Debug.Log("Ganhou " + valorMoeda + " dinheiro! Total: " + dinheiro);
            
            // Destruir a moeda após coletar
            Destroy(other.gameObject);
        }
    }

    void AtualizarTextoDinheiro()
    {
        if (textoDinheiro != null)
        {
            textoDinheiro.text = "Dinheiro: " + dinheiro;
        }
    }
}