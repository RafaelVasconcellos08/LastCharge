using UnityEngine;

public class BateriaColetavel : MonoBehaviour
{
    public GameManager gameManager;

    private void Start()
    {
        Collider col = GetComponent<Collider>();
        if (col == null)
            Debug.LogError("[Bateria] Sem Collider na raiz!", this);
        else if (!col.isTrigger)
            Debug.LogError("[Bateria] O Collider NÃO está como Is Trigger!", this);
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("[Bateria] Tocou em: " + other.name + " | tag: " + other.tag);

        if (!other.CompareTag("Player")) return;

        if (gameManager == null)
        {
            gameManager = FindFirstObjectByType<GameManager>();
            if (gameManager == null)
            {
                Debug.LogError("[Bateria] GameManager não encontrado na cena!", this);
                return;
            }
        }

        gameManager.ColetarBateria();
        AudioManager.Instance.TocarColetar();
        Destroy(gameObject);
    }
}