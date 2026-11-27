
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;


public class GameManager : MonoBehaviour
{
    [Header("Baterias")]
    public int bateriasColetadas = 0;
    public int totalBaterias = 5;
    public TMP_Text textoBaterias;

    [Header("Vidas")]
    public int vidas = 3;
    public TMP_Text textoVidas;

    [Header("Pontuacao")]
    public int pontuacao = 0;
    public int pontosPorBateria = 100;
    public TMP_Text textoPontuacao;

    [Header("Game Over")]
    public GameObject telaGameOver;
    public GameObject telaVitoria;

    public int pontosPorVida = 100;

    [Header("HUD")]
    public HUDController hud;

    public bool jogoEncerrado = false;

    void Start()
    {
        Time.timeScale = 1f;

        if (hud == null)
            hud = new GameObject("HUD").AddComponent<HUDController>();

        AtualizarHUD();

    telaGameOver.SetActive(false);
    telaVitoria.SetActive(false);

        telaGameOver.SetActive(false);
        telaVitoria.SetActive(false);
    }

    public void ColetarBateria()
    {
        if (jogoEncerrado)
            return;

        bateriasColetadas++;
        pontuacao += pontosPorBateria;

        Debug.Log("Baterias: " + bateriasColetadas + "/" + totalBaterias);
        Debug.Log("Pontuacao: " + pontuacao);

        AtualizarHUD();
    }

    void MostrarResumo()
    {
        int pontosFinais = pontuacao + vidas * pontosPorVida;

        if (hud != null)
            hud.MostrarResumo(bateriasColetadas, totalBaterias, vidas, pontosPorVida, pontosFinais);
    }

    public void ReceberDano()
    {
        if (jogoEncerrado)
            return;

        vidas--;

        Debug.Log("Vidas restantes: " + vidas);

        AtualizarHUD();

        if (vidas <= 0)
        {
            EncerrarPartida();
        }
    }

    void EncerrarPartida()
    {
        jogoEncerrado = true;
        telaGameOver.SetActive(true);
        MostrarResumo();
        Time.timeScale = 0f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Debug.Log("GAME OVER!");
    }

    public void ReiniciarJogo()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

    void AtualizarHUD()
    {
        if (hud != null)
            hud.Atualizar(vidas, bateriasColetadas, totalBaterias, pontuacao);

        // Esconde os textos antigos
        if (textoBaterias != null) textoBaterias.gameObject.SetActive(false);
        if (textoVidas != null) textoVidas.gameObject.SetActive(false);
        if (textoPontuacao != null) textoPontuacao.gameObject.SetActive(false);
    }
    public void TentarVencer()
    {
        if (jogoEncerrado)
            return;

        if (bateriasColetadas >= totalBaterias)
        {
            jogoEncerrado = true;

            telaVitoria.SetActive(true);
            MostrarResumo();

            Time.timeScale = 0f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            Debug.Log("VOCE VENCEU!");
        }
        else
        {
            Debug.Log("Voce ainda precisa coletar todas as baterias!");
        }
    }
}
