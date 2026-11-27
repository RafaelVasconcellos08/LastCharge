
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Sons")]
    public AudioClip somColetar;
    public AudioClip somPassosRobo;
    public AudioClip somAtaque;

    [Header("Sons Opcionais")]
    public AudioClip somVitoria;
    public AudioClip somGameOver;
    public AudioClip musicaFundo;
    public bool usarAmbienteGerado = false;

    [Header("Volume")]
    [Range(0f, 1f)] public float volumeSfx = 0.8f;
    [Range(0f, 1f)] public float volumeMusica = 0.25f;

    private AudioSource sfx;
    private AudioSource musica;

    private AudioSource passos;

    private const int SR = 44100;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        sfx = gameObject.AddComponent<AudioSource>();
        sfx.playOnAwake = false;
        sfx.spatialBlend = 0f;

        passos = gameObject.AddComponent<AudioSource>();
        passos.playOnAwake = false;
        passos.loop = true;
        passos.spatialBlend = 0f;

        musica = gameObject.AddComponent<AudioSource>();
        musica.playOnAwake = false;
        musica.loop = true;
        musica.spatialBlend = 0f;
        musica.volume = volumeMusica;

        if (somVitoria == null)
            somVitoria = GerarNotas(
                "vitoria",
                new float[] { 523f, 659f, 784f, 1047f },
                0.13f, 0.6f, false, 4f
            );

        if (somGameOver == null)
            somGameOver = GerarNotas(
                "gameover",
                new float[] { 392f, 330f, 262f, 196f },
                0.25f, 0.8f, true, 3f
            );

        if (musicaFundo == null && usarAmbienteGerado)
            musicaFundo = GerarAmbiente();

        if (musicaFundo != null)
        {
            musica.clip = musicaFundo;
            musica.Play();
        }
    }

    void Update()
    {
        musica.volume = volumeMusica;
    }

    // COLETA

    public void TocarColetar()
    {
        TocarSom(somColetar);
    }

    // PASSOS

    //public void TocarPassos()
    //{
    //    TocarSom(somPassosRobo);
    //}

    public void IniciarPassos()
    {
        if (somPassosRobo != null && !passos.isPlaying)
        {
            passos.clip = somPassosRobo;
            passos.volume = volumeSfx;
            passos.Play();
        }
    }

    public void PararPassos()
    {
        passos.Stop();
    }
    // ATAQUE

    public void TocarAtaque()
    {
        TocarSom(somAtaque);
    }

    public void TocarAtaqueEm(Vector3 posicao)
    {
        if (somAtaque != null)
        {
            AudioSource.PlayClipAtPoint(
                somAtaque,
                posicao,
                volumeSfx
            );
        }
    }

    // FUNCAO GERAL DE SONS

    private void TocarSom(AudioClip clip)
    {
        if (clip != null)
            sfx.PlayOneShot(clip, volumeSfx);
    }

    // VITORIA

    public void TocarVitoria()
    {
        musica.Stop();
        TocarSom(somVitoria);
    }

    // GAME OVER

    public void TocarGameOver()
    {
        musica.Stop();
        TocarSom(somGameOver);
    }

    // GERACAO DE SONS

    AudioClip GerarNotas(
        string nome,
        float[] notas,
        float duracaoNota,
        float duracaoUltima,
        bool quadrada,
        float decaimento
    )
    {
        int[] tam = new int[notas.Length];
        int total = 0;

        for (int i = 0; i < notas.Length; i++)
        {
            float d = (i == notas.Length - 1)
                ? duracaoUltima
                : duracaoNota;

            tam[i] = (int)(d * SR);
            total += tam[i];
        }

        float[] dados = new float[total];
        int pos = 0;

        for (int i = 0; i < notas.Length; i++)
        {
            float fase = 0f;

            for (int s = 0; s < tam[i]; s++)
            {
                float t = (float)s / SR;

                fase += 2f * Mathf.PI * notas[i] / SR;

                float onda = Mathf.Sin(fase);

                if (quadrada)
                    onda = Mathf.Sign(onda) * 0.35f + onda * 0.3f;

                float env = Mathf.Min(1f, t / 0.005f)
                    * Mathf.Exp(-t * decaimento);

                float fade = Mathf.Min(
                    1f,
                    (tam[i] - s) / (0.01f * SR)
                );

                dados[pos + s] = onda * env * fade * 0.6f;
            }

            pos += tam[i];
        }

        return CriarClip(nome, dados);
    }

    AudioClip GerarAmbiente()
    {
        float dur = 4f;
        int n = (int)(dur * SR);

        float[] dados = new float[n];

        for (int s = 0; s < n; s++)
        {
            float t = (float)s / SR;

            float tremulo = 0.75f + 0.25f *
                Mathf.Sin(2f * Mathf.PI * 0.5f * t);

            float v =
                Mathf.Sin(2f * Mathf.PI * 55f * t) * 0.5f +
                Mathf.Sin(2f * Mathf.PI * 82.5f * t) * 0.3f +
                Mathf.Sin(2f * Mathf.PI * 110f * t) * 0.2f;

            dados[s] = v * tremulo * 0.5f;
        }

        return CriarClip("ambiente", dados);
    }

    AudioClip CriarClip(string nome, float[] dados)
    {
        AudioClip clip = AudioClip.Create(
            nome,
            dados.Length,
            1,
            SR,
            false
        );

        clip.SetData(dados, 0);

        return clip;
    }
}
