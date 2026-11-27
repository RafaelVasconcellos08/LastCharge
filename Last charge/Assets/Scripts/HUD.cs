using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HUDController : MonoBehaviour
{

    [Header("Resumo final")]
    public Vector2 posicaoResumo = new Vector2(0f, -120f);   // relativo ao centro da tela
    public Vector2 tamanhoResumo = new Vector2(900f, 260f);

    GameObject painelResumo;
    TMP_Text textoResumo;

    [Header("Cores")]
    public Color corCoracaoCheio = new Color(1f, 0.25f, 0.3f);
    public Color corCoracaoVazio = new Color(0.25f, 0.25f, 0.3f, 0.7f);
    public Color corBarra = new Color(1f, 0.85f, 0.1f);
    public Color corFundoBarra = new Color(0f, 0f, 0f, 0.55f);
    public Color corPontuacao = Color.white;

    [Header("Layout")]
    public float margem = 40f;
    public float tamanhoCoracao = 60f;
    public float espacoCoracao = 10f;
    public Vector2 tamanhoBarra = new Vector2(420f, 34f);

    Transform raiz;
    Image[] coracoes;
    RectTransform barraFill;
    Image barraFillImg;
    TMP_Text textoBarra;
    TMP_Text textoPontos;
    RectTransform pontosRect;
    Sprite spriteCoracao;

    bool primeiraVez = true;
    float fillAlvo, fillAtual;
    float pontosAlvo, pontosExibidos;
    float pulso;

    void Awake()
    {
        spriteCoracao = CriarSpriteCoracao();
        CriarCanvas();
        CriarBarra();
        CriarPontuacao();
    }

    // Chamado pelo GameManager
    public void Atualizar(int vidas, int baterias, int totalBaterias, int pontos)
    {
        if (coracoes == null) CriarCoracoes(Mathf.Max(vidas, 1));

        for (int i = 0; i < coracoes.Length; i++)
            coracoes[i].color = i < vidas ? corCoracaoCheio : corCoracaoVazio;

        fillAlvo = totalBaterias > 0 ? Mathf.Clamp01((float)baterias / totalBaterias) : 0f;
        textoBarra.text = "BATERIAS  " + baterias + "/" + totalBaterias;

        if (!primeiraVez && pontos != (int)pontosAlvo) pulso = 1f;
        pontosAlvo = pontos;

        if (primeiraVez)
        {
            pontosExibidos = pontos;
            fillAtual = fillAlvo;
            primeiraVez = false;
        }
    }

        public void MostrarResumo(int baterias, int totalBaterias, int vidas, int pontosPorVida, int pontosFinais)
    {
        if (painelResumo == null) CriarResumo();

        textoResumo.text =
            "Baterias coletadas: <color=#FFD91A>" + baterias + "/" + totalBaterias + "</color>\n" +
            "Vidas restantes: <color=#FF4D5A>" + vidas + "</color> " +
            "<size=130%><b>Pontuação final: <color=#FFD91A>" + pontosFinais.ToString("N0") + "</color></b></size>";

        painelResumo.SetActive(true);
    }

    void CriarResumo()
    {
        GameObject c = new GameObject("Resumo_Canvas");
        c.transform.SetParent(transform, false);

        Canvas canvas = c.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100; // fica por cima das telas de Game Over e Vitória

        CanvasScaler scaler = c.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        painelResumo = c;

        RectTransform painel = CriarRect("Painel", c.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            posicaoResumo, tamanhoResumo);
        Image fundo = painel.gameObject.AddComponent<Image>();
        fundo.color = new Color(0f, 0f, 0f, 0.65f);
        fundo.raycastTarget = false;

        RectTransform texto = CriarRect("Texto", painel, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            Vector2.zero, Vector2.zero);
        texto.anchorMin = Vector2.zero;
        texto.anchorMax = Vector2.one;
        texto.offsetMin = new Vector2(30f, 20f);
        texto.offsetMax = new Vector2(-30f, -20f);

        textoResumo = CriarTexto(texto, "", 40f, Color.white, TextAlignmentOptions.Center);
        textoResumo.textWrappingMode = TextWrappingModes.Normal;
    }

    void Update()
    {
        float dt = Time.unscaledDeltaTime;

        fillAtual = Mathf.Lerp(fillAtual, fillAlvo, 8f * dt);
        barraFill.anchorMax = new Vector2(fillAtual, 1f);
        barraFillImg.enabled = fillAtual > 0.01f;

        float vel = Mathf.Max(150f, Mathf.Abs(pontosAlvo - pontosExibidos) * 5f);
        pontosExibidos = Mathf.MoveTowards(pontosExibidos, pontosAlvo, vel * dt);
        textoPontos.text = Mathf.RoundToInt(pontosExibidos).ToString("N0");

        pulso = Mathf.MoveTowards(pulso, 0f, 3f * dt);
        pontosRect.localScale = Vector3.one * (1f + pulso * 0.25f);
    }

    // ---------- Construção da interface ----------

    void CriarCanvas()
    {
        GameObject c = new GameObject("HUD_Canvas");
        c.transform.SetParent(transform, false);

        Canvas canvas = c.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = -10; // fica atrás das telas de Game Over e Vitória

        CanvasScaler scaler = c.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        raiz = c.transform;
    }

    void CriarCoracoes(int quantidade)
    {
        RectTransform grupo = CriarRect("Vidas", raiz, new Vector2(0, 1), new Vector2(0, 1),
            new Vector2(margem, -margem), new Vector2(quantidade * (tamanhoCoracao + espacoCoracao), tamanhoCoracao));

        coracoes = new Image[quantidade];
        for (int i = 0; i < quantidade; i++)
        {
            RectTransform r = CriarRect("Coracao" + i, grupo, new Vector2(0, 1), new Vector2(0, 1),
                new Vector2(i * (tamanhoCoracao + espacoCoracao), 0f), new Vector2(tamanhoCoracao, tamanhoCoracao));

            Image img = r.gameObject.AddComponent<Image>();
            img.sprite = spriteCoracao;
            img.color = corCoracaoCheio;
            coracoes[i] = img;
        }
    }

    void CriarBarra()
    {
        RectTransform fundo = CriarRect("BarraBaterias", raiz, new Vector2(0, 0), new Vector2(0, 0),
            new Vector2(margem, margem), tamanhoBarra);
        fundo.gameObject.AddComponent<Image>().color = corFundoBarra;

        barraFill = CriarRect("Fill", fundo, Vector2.zero, new Vector2(0, 0.5f), Vector2.zero, Vector2.zero);
        barraFill.anchorMin = new Vector2(0, 0);
        barraFill.anchorMax = new Vector2(0, 1);
        barraFill.offsetMin = new Vector2(4, 4);
        barraFill.offsetMax = new Vector2(-4, -4);
        barraFillImg = barraFill.gameObject.AddComponent<Image>();
        barraFillImg.color = corBarra;

        RectTransform rotulo = CriarRect("Rotulo", fundo, new Vector2(0, 1), new Vector2(0, 0),
            new Vector2(2, 6), new Vector2(tamanhoBarra.x, 36f));
        textoBarra = CriarTexto(rotulo, "BATERIAS  0/5", 28f, corBarra, TextAlignmentOptions.BottomLeft);
    }

    void CriarPontuacao()
    {
        pontosRect = CriarRect("Pontuacao", raiz, new Vector2(1, 1), new Vector2(1, 1),
            new Vector2(-margem, -margem), new Vector2(400f, 110f));

        RectTransform rotulo = CriarRect("Rotulo", pontosRect, new Vector2(1, 1), new Vector2(1, 1),
            Vector2.zero, new Vector2(400f, 34f));
        CriarTexto(rotulo, "PONTOS", 28f, new Color(1f, 0.85f, 0.1f), TextAlignmentOptions.TopRight);

        RectTransform numero = CriarRect("Numero", pontosRect, new Vector2(1, 1), new Vector2(1, 1),
            new Vector2(0, -32f), new Vector2(400f, 80f));
        textoPontos = CriarTexto(numero, "0", 68f, corPontuacao, TextAlignmentOptions.TopRight);
        textoPontos.fontStyle = FontStyles.Bold;
    }

    // ---------- Utilitários ----------

    RectTransform CriarRect(string nome, Transform pai, Vector2 ancora, Vector2 pivo, Vector2 pos, Vector2 tamanho)
    {
        GameObject go = new GameObject(nome, typeof(RectTransform));
        go.transform.SetParent(pai, false);
        RectTransform r = go.GetComponent<RectTransform>();
        r.anchorMin = ancora;
        r.anchorMax = ancora;
        r.pivot = pivo;
        r.anchoredPosition = pos;
        r.sizeDelta = tamanho;
        return r;
    }

    TMP_Text CriarTexto(RectTransform rect, string texto, float tamanho, Color cor, TextAlignmentOptions alinhamento)
    {
        TextMeshProUGUI t = rect.gameObject.AddComponent<TextMeshProUGUI>();
        t.text = texto;
        t.fontSize = tamanho;
        t.color = cor;
        t.alignment = alinhamento;
        t.textWrappingMode = TextWrappingModes.NoWrap;
        t.raycastTarget = false;
        t.outlineWidth = 0.25f;
        t.outlineColor = new Color32(0, 0, 0, 255);
        return t;
    }

    // Gera um sprite de coração por código (não precisa de imagem)
    Sprite CriarSpriteCoracao()
    {
        int res = 128;
        Texture2D tex = new Texture2D(res, res, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;

        for (int y = 0; y < res; y++)
        {
            for (int x = 0; x < res; x++)
            {
                int dentro = 0;
                for (int sy = 0; sy < 3; sy++)
                {
                    for (int sx = 0; sx < 3; sx++)
                    {
                        float u = (x + (sx + 0.5f) / 3f) / res;
                        float v = (y + (sy + 0.5f) / 3f) / res;
                        float px = (u - 0.5f) * 2.6f;
                        float py = (v - 0.5f) * 2.6f + 0.1f;
                        float a = px * px + py * py - 1f;
                        if (a * a * a - px * px * py * py * py <= 0f) dentro++;
                    }
                }
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, dentro / 9f));
            }
        }
        tex.Apply();

        return Sprite.Create(tex, new Rect(0, 0, res, res), new Vector2(0.5f, 0.5f), 100f);
    }
}