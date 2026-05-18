using UnityEngine;

/// <summary>
/// Gerenciador principal do Museu VR de Segurança Digital.
/// Controla estado global da cena e referências compartilhadas.
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Configurações Gerais")]
    [Tooltip("Tempo (em segundos) que cada painel informativo fica visível.")]
    public float panelDisplayTime = 5f;

    [Header("Áudio")]
    [Tooltip("AudioSource para efeitos sonoros globais (cliques, feedbacks).")]
    public AudioSource sfxSource;

    private int estacoesVisitadas = 0;

    void Awake()
    {
        // Padrão Singleton: garante uma única instância do GameManager na cena.
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void Start()
    {
        Debug.Log("[Museu VR] GameManager iniciado. Bem-vindo ao Museu de Segurança Digital!");
    }

    /// <summary>
    /// Marca que o jogador visitou uma estação. Chamado pelos scripts de cada estação.
    /// </summary>
    public void RegistrarVisita(string nomeEstacao)
    {
        estacoesVisitadas++;
        Debug.Log($"[Museu VR] Estação visitada: {nomeEstacao}. Total: {estacoesVisitadas}/5");

        if (estacoesVisitadas >= 5)
        {
            Debug.Log("[Museu VR] Parabéns! Você completou o tour do museu.");
        }
    }

    /// <summary>
    /// Toca um efeito sonoro global. Útil para feedback de interação.
    /// </summary>
    public void TocarSFX(AudioClip clip)
    {
        if (sfxSource != null && clip != null)
        {
            sfxSource.PlayOneShot(clip);
        }
    }
}