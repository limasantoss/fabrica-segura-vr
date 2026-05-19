using UnityEngine;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

[DisallowMultipleComponent]
public class BotaoEmergenciaInterativo : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform jogador;
    [SerializeField] private Renderer luzStatusRenderer;
    [SerializeField] private Renderer botaoRenderer;
    [SerializeField] private Renderer[] maquinaRenderers;
    [SerializeField] private Renderer[] esteiraRenderers;
    [SerializeField] private Renderer[] painelRenderers;
    [SerializeField] private TextMesh textoInstrucao;
    [SerializeField] private TextMesh textoPainel;
    [SerializeField] private AudioSource audioSource;

    [Header("Materials")]
    [SerializeField] private Material materialLuzNormal;
    [SerializeField] private Material materialLuzEmergencia;
    [SerializeField] private Material materialBotaoNormal;
    [SerializeField] private Material materialBotaoEmergencia;
    [SerializeField] private Material materialMaquinaNormal;
    [SerializeField] private Material materialEsteiraNormal;
    [SerializeField] private Material materialPainelNormal;
    [SerializeField] private Material materialAlerta;

    [Header("Interaction")]
    [SerializeField] private float distanciaInteracao = 2.5f;
    [SerializeField] private string mensagemInicial = "Treinamento de Seguran\u00E7a Industrial";
    [SerializeField] private string mensagemAproximacao = "Pressione E para acionar a parada de emerg\u00EAncia.";
    [SerializeField] private string mensagemRearme = "Pressione E para restabelecer a linha com seguran\u00E7a.";
    [SerializeField] private string mensagemEmergencia = "Parada de emerg\u00EAncia acionada com seguran\u00E7a.";
    [SerializeField] private string mensagemNormal = "Linha operando normalmente.";

    private bool emergenciaAtiva;
    private bool jaInteragiu;
    private AudioClip clipEmergenciaAtiva;
    private AudioClip clipEmergenciaNormal;

    private void Awake()
    {
        EnsureAudioSource();
        CriarClipsDeAlerta();
        AplicarEstadoVisual();
        AtualizarMensagens(false);
    }

    private void Update()
    {
        var podeInteragir = PodeInteragir();

        if (podeInteragir && InteracaoPressionadaNesteFrame())
        {
            AlternarEstadoDeEmergencia();
            podeInteragir = PodeInteragir();
        }

        AtualizarMensagens(podeInteragir);
    }

    public void Configure(
        Transform referenciaJogador,
        Renderer referenciaLuzStatus,
        Renderer referenciaBotao,
        Renderer[] referenciasMaquina,
        Renderer[] referenciasEsteira,
        Renderer[] referenciasPainel,
        TextMesh referenciaTextoInstrucao,
        TextMesh referenciaTextoPainel,
        AudioSource referenciaAudio,
        Material referenciaMaterialLuzNormal,
        Material referenciaMaterialLuzEmergencia,
        Material referenciaMaterialBotaoNormal,
        Material referenciaMaterialBotaoEmergencia,
        Material referenciaMaterialMaquinaNormal,
        Material referenciaMaterialEsteiraNormal,
        Material referenciaMaterialPainelNormal,
        Material referenciaMaterialAlerta)
    {
        jogador = referenciaJogador;
        luzStatusRenderer = referenciaLuzStatus;
        botaoRenderer = referenciaBotao;
        maquinaRenderers = referenciasMaquina;
        esteiraRenderers = referenciasEsteira;
        painelRenderers = referenciasPainel;
        textoInstrucao = referenciaTextoInstrucao;
        textoPainel = referenciaTextoPainel;
        audioSource = referenciaAudio;
        materialLuzNormal = referenciaMaterialLuzNormal;
        materialLuzEmergencia = referenciaMaterialLuzEmergencia;
        materialBotaoNormal = referenciaMaterialBotaoNormal;
        materialBotaoEmergencia = referenciaMaterialBotaoEmergencia;
        materialMaquinaNormal = referenciaMaterialMaquinaNormal;
        materialEsteiraNormal = referenciaMaterialEsteiraNormal;
        materialPainelNormal = referenciaMaterialPainelNormal;
        materialAlerta = referenciaMaterialAlerta;

        EnsureAudioSource();
        CriarClipsDeAlerta();
        AplicarEstadoVisual();
        AtualizarMensagens(false);
    }

    private bool PodeInteragir()
    {
        if (jogador == null)
        {
            return false;
        }

        return Vector3.Distance(jogador.position, transform.position) <= distanciaInteracao;
    }

    private void AlternarEstadoDeEmergencia()
    {
        emergenciaAtiva = !emergenciaAtiva;
        jaInteragiu = true;

        AplicarEstadoVisual();
        ReproduzirSomDeAlerta();
    }

    private void AplicarEstadoVisual()
    {
        SetRendererMaterial(luzStatusRenderer, emergenciaAtiva ? materialLuzEmergencia : materialLuzNormal);
        SetRendererMaterial(botaoRenderer, emergenciaAtiva ? materialBotaoEmergencia : materialBotaoNormal);
        SetRendererMaterials(maquinaRenderers, emergenciaAtiva ? materialAlerta : materialMaquinaNormal);
        SetRendererMaterials(esteiraRenderers, emergenciaAtiva ? materialAlerta : materialEsteiraNormal);
        SetRendererMaterials(painelRenderers, emergenciaAtiva ? materialAlerta : materialPainelNormal);
    }

    private void AtualizarMensagens(bool podeInteragir)
    {
        string mensagemAtual;

        if (podeInteragir)
        {
            mensagemAtual = emergenciaAtiva ? mensagemRearme : mensagemAproximacao;
        }
        else if (emergenciaAtiva)
        {
            mensagemAtual = mensagemEmergencia;
        }
        else if (jaInteragiu)
        {
            mensagemAtual = mensagemNormal;
        }
        else
        {
            mensagemAtual = mensagemInicial;
        }

        SetText(textoInstrucao, mensagemAtual);
        SetText(textoPainel, mensagemAtual);
    }

    private void EnsureAudioSource()
    {
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }

        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        audioSource.playOnAwake = false;
        audioSource.loop = false;
        audioSource.spatialBlend = 0.35f;
        audioSource.minDistance = 1f;
        audioSource.maxDistance = 10f;
    }

    private void CriarClipsDeAlerta()
    {
        if (clipEmergenciaAtiva == null)
        {
            clipEmergenciaAtiva = CriarTom("EmergenciaAtiva", 880f, 0.22f, 0.16f);
        }

        if (clipEmergenciaNormal == null)
        {
            clipEmergenciaNormal = CriarTom("EmergenciaNormal", 520f, 0.16f, 0.12f);
        }
    }

    private void ReproduzirSomDeAlerta()
    {
        if (audioSource == null)
        {
            return;
        }

        var clip = emergenciaAtiva ? clipEmergenciaAtiva : clipEmergenciaNormal;
        if (clip != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }

    private static AudioClip CriarTom(string nome, float frequencia, float duracao, float volume)
    {
        const int sampleRate = 44100;
        var sampleCount = Mathf.CeilToInt(sampleRate * duracao);
        var samples = new float[sampleCount];

        for (var i = 0; i < sampleCount; i++)
        {
            var progress = (float)i / sampleCount;
            var envelope = Mathf.Clamp01(1f - progress);
            samples[i] = Mathf.Sin(2f * Mathf.PI * frequencia * i / sampleRate) * volume * envelope;
        }

        var clip = AudioClip.Create(nome, sampleCount, 1, sampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }

    private static void SetRendererMaterials(Renderer[] renderers, Material material)
    {
        if (renderers == null)
        {
            return;
        }

        foreach (var renderer in renderers)
        {
            SetRendererMaterial(renderer, material);
        }
    }

    private static void SetRendererMaterial(Renderer renderer, Material material)
    {
        if (renderer == null || material == null)
        {
            return;
        }

        renderer.sharedMaterial = material;
    }

    private static void SetText(TextMesh targetText, string value)
    {
        if (targetText != null)
        {
            targetText.text = value;
        }
    }

    private static bool InteracaoPressionadaNesteFrame()
    {
#if ENABLE_INPUT_SYSTEM
        var keyboard = Keyboard.current;
        return keyboard != null && keyboard.eKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.E);
#endif
    }
}
