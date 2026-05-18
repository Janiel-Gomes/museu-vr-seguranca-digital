using UnityEngine;

/// <summary>
/// Faz o objeto girar suavemente em torno de um eixo.
/// Útil para dar vida visual aos cubos das estações do museu.
/// </summary>
public class RotacaoSuave : MonoBehaviour
{
    [Tooltip("Velocidade de rotação em graus por segundo.")]
    public Vector3 velocidadeRotacao = new Vector3(0f, 30f, 0f);

    [Tooltip("Se ativado, o objeto também flutua para cima e para baixo.")]
    public bool flutuar = true;

    [Tooltip("Altura da flutuação (amplitude).")]
    public float amplitudeFlutuacao = 0.1f;

    [Tooltip("Velocidade da flutuação.")]
    public float velocidadeFlutuacao = 1f;

    private Vector3 posicaoOriginal;

    void Start()
    {
        posicaoOriginal = transform.localPosition;
    }

    void Update()
    {
        // Rotação contínua
        transform.Rotate(velocidadeRotacao * Time.deltaTime);

        // Flutuação senoidal
        if (flutuar)
        {
            float offsetY = Mathf.Sin(Time.time * velocidadeFlutuacao) * amplitudeFlutuacao;
            transform.localPosition = posicaoOriginal + new Vector3(0f, offsetY, 0f);
        }
    }
}