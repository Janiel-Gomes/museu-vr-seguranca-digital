using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

/// <summary>
/// Estação informativa do Museu de Segurança Digital.
/// Quando o jogador interage (Hover ou Select), exibe um painel informativo
/// e registra a visita no GameManager.
/// 
/// Requer: XRSimpleInteractable no mesmo GameObject.
/// </summary>
[RequireComponent(typeof(XRSimpleInteractable))]
public class EstacaoInterativa : MonoBehaviour
{
    [Header("Identificação da Estação")]
    [Tooltip("Nome curto da estação (ex: Senhas, Phishing, 2FA, LGPD, Engenharia Social).")]
    public string nomeEstacao = "Estação";

    [TextArea(3, 6)]
    [Tooltip("Texto informativo que aparece quando o jogador interage com a estação.")]
    public string textoInformativo = "Texto educativo sobre o tema.";

    [Header("Visual / Feedback")]
    [Tooltip("Painel informativo (GameObject) que será ativado/desativado ao interagir.")]
    public GameObject painelInfo;

    [Tooltip("Cor de destaque quando o jogador está olhando para a estação.")]
    public Color corHover = Color.yellow;

    [Tooltip("AudioClip tocado ao interagir com a estação.")]
    public AudioClip somInteracao;

    private Renderer rend;
    private Color corOriginal;
    private XRSimpleInteractable interactable;
    private bool jaVisitada = false;

    void Awake()
    {
        rend = GetComponent<Renderer>();
        if (rend != null)
        {
            corOriginal = rend.material.color;
        }

        interactable = GetComponent<XRSimpleInteractable>();
    }

    void OnEnable()
    {
        // Inscreve nos eventos do XR Toolkit
        interactable.hoverEntered.AddListener(OnHoverEnter);
        interactable.hoverExited.AddListener(OnHoverExit);
        interactable.selectEntered.AddListener(OnSelectEnter);
    }

    void OnDisable()
    {
        interactable.hoverEntered.RemoveListener(OnHoverEnter);
        interactable.hoverExited.RemoveListener(OnHoverExit);
        interactable.selectEntered.RemoveListener(OnSelectEnter);
    }

    void Start()
    {
        // Painel começa escondido
        if (painelInfo != null)
        {
            painelInfo.SetActive(false);
        }
    }

    private void OnHoverEnter(HoverEnterEventArgs args)
    {
        if (rend != null) rend.material.color = corHover;
    }

    private void OnHoverExit(HoverExitEventArgs args)
    {
        if (rend != null) rend.material.color = corOriginal;
    }

    private void OnSelectEnter(SelectEnterEventArgs args)
    {
        Debug.Log($"[Museu VR] Interação com estação: {nomeEstacao}");
        Debug.Log($"[Museu VR] {textoInformativo}");

        // Mostra o painel informativo
        if (painelInfo != null)
        {
            painelInfo.SetActive(true);
            CancelInvoke(nameof(EsconderPainel));
            Invoke(nameof(EsconderPainel), GameManager.Instance != null ? GameManager.Instance.panelDisplayTime : 5f);
        }

        // Toca som de feedback
        if (GameManager.Instance != null && somInteracao != null)
        {
            GameManager.Instance.TocarSFX(somInteracao);
        }

        // Registra visita (uma vez só)
        if (!jaVisitada)
        {
            jaVisitada = true;
            if (GameManager.Instance != null)
            {
                GameManager.Instance.RegistrarVisita(nomeEstacao);
            }
        }
    }

    private void EsconderPainel()
    {
        if (painelInfo != null) painelInfo.SetActive(false);
    }
}