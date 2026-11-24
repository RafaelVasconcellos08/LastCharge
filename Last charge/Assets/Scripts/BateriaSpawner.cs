using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class BateriaSpawner : MonoBehaviour
{
    [Header("Spawn")]
    public GameObject bateriaPrefab;          // arraste o prefab "Canister"
    public int quantidade = 5;
    public float alturaDoChao = 1f;           // quanto acima do NavMesh a bateria fica
    public float distanciaMinimaEntreBaterias = 5f;

    [Header("Referências")]
    public GameManager gameManager;           // arraste o GameManager da cena

    void Start()
    {
        SpawnBaterias();
    }

    void SpawnBaterias()
    {
        NavMeshTriangulation tri = NavMesh.CalculateTriangulation();

        if (tri.indices.Length < 3)
        {
            Debug.LogWarning("NavMesh vazio. Faça o Bake antes de dar Play.");
            return;
        }

        // Área de cada triângulo, para sortear de forma proporcional
        int totalTriangulos = tri.indices.Length / 3;
        float[] areasAcumuladas = new float[totalTriangulos];
        float areaTotal = 0f;

        for (int i = 0; i < totalTriangulos; i++)
        {
            Vector3 a = tri.vertices[tri.indices[i * 3]];
            Vector3 b = tri.vertices[tri.indices[i * 3 + 1]];
            Vector3 c = tri.vertices[tri.indices[i * 3 + 2]];
            areaTotal += Vector3.Cross(b - a, c - a).magnitude * 0.5f;
            areasAcumuladas[i] = areaTotal;
        }

        List<Vector3> posicoes = new List<Vector3>();
        int tentativas = 0;

        while (posicoes.Count < quantidade && tentativas < quantidade * 50)
        {
            tentativas++;

            // Sorteia um triângulo ponderado pela área
            float r = Random.value * areaTotal;
            int t = System.Array.BinarySearch(areasAcumuladas, r);
            if (t < 0) t = ~t;
            t = Mathf.Clamp(t, 0, totalTriangulos - 1);

            Vector3 a = tri.vertices[tri.indices[t * 3]];
            Vector3 b = tri.vertices[tri.indices[t * 3 + 1]];
            Vector3 c = tri.vertices[tri.indices[t * 3 + 2]];

            // Ponto aleatório dentro do triângulo
            float u = Random.value, v = Random.value;
            if (u + v > 1f) { u = 1f - u; v = 1f - v; }
            Vector3 ponto = a + u * (b - a) + v * (c - a);

            // Evita baterias grudadas umas nas outras
            bool muitoPerto = false;
            foreach (Vector3 p in posicoes)
            {
                if (Vector3.Distance(p, ponto) < distanciaMinimaEntreBaterias)
                {
                    muitoPerto = true;
                    break;
                }
            }
            if (muitoPerto) continue;

            posicoes.Add(ponto);
        }

        foreach (Vector3 pos in posicoes)
        {
            GameObject obj = Instantiate(bateriaPrefab, pos + Vector3.up * alturaDoChao, Quaternion.identity);

            BateriaColetavel bat = obj.GetComponent<BateriaColetavel>();
            if (bat != null) bat.gameManager = gameManager;
        }

        if (posicoes.Count < quantidade)
            Debug.LogWarning($"Só foi possível posicionar {posicoes.Count} de {quantidade} baterias. Diminua a distância mínima.");
    }
}