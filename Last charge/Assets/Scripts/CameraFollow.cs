using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Alvo")]
    public Transform jogador;

    [Header("Camera")]
    public float distancia = 5f;
    public float altura = 2f;
    public float alturaMaximaCamera = 3.5f;
    public float sensibilidadeMouse = 3f;
    public float suavidade = 10f;

    [Header("Colisão")]
    public LayerMask camadasColisao = ~0;
    public float raioColisao = 0.3f;
    public float distanciaMinima = 0.5f;

    private float rotacaoHorizontal;
    private float rotacaoVertical = 15f;
    private float distanciaAtual;

    void Start()
    {
        distanciaAtual = distancia;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void LateUpdate()
    {
        if (jogador == null)
            return;

        rotacaoHorizontal += Input.GetAxis("Mouse X") * sensibilidadeMouse;
        rotacaoVertical -= Input.GetAxis("Mouse Y") * sensibilidadeMouse;

        rotacaoVertical = Mathf.Clamp(rotacaoVertical, -20f, 60f);

        Quaternion rotacao = Quaternion.Euler(
            rotacaoVertical,
            rotacaoHorizontal,
            0f
        );

        Vector3 pivo = jogador.position + Vector3.up * altura;
        Vector3 direcao = rotacao * Vector3.back;

        float distanciaPermitida = CalcularDistanciaLivre(pivo, direcao);

        if (distanciaPermitida < distanciaAtual)
            distanciaAtual = distanciaPermitida;
        else
            distanciaAtual = Mathf.Lerp(
                distanciaAtual,
                distanciaPermitida,
                suavidade * Time.deltaTime
            );

    Vector3 posicaoFinal = pivo + direcao * distanciaAtual;
    posicaoFinal.y = Mathf.Min(posicaoFinal.y, jogador.position.y + alturaMaximaCamera);
    transform.position = posicaoFinal;
        transform.LookAt(pivo);
    }

    float CalcularDistanciaLivre(Vector3 origem, Vector3 direcao)
    {
        float menor = distancia;

        RaycastHit[] hits = Physics.SphereCastAll(
            origem,
            raioColisao,
            direcao,
            distancia,
            camadasColisao,
            QueryTriggerInteraction.Ignore
        );

        foreach (RaycastHit hit in hits)
        {
            if (hit.transform.IsChildOf(jogador)) continue;
            if (hit.collider.CompareTag("Player")) continue;
            if (hit.distance <= 0f) continue;

            if (hit.distance < menor)
                menor = hit.distance;
        }

        return Mathf.Max(menor, distanciaMinima);
    }

    void OnApplicationFocus(bool foco)
    {
        Cursor.lockState = foco
            ? CursorLockMode.Locked
            : CursorLockMode.None;

        Cursor.visible = !foco;
    }
}