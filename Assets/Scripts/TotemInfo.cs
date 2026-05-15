using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Script simples para exibir informações de um totem educativo.
/// Pode ser usado em botões ou objetos interativos da cena.
/// </summary>
public class TotemInfo : MonoBehaviour
{
    [TextArea(3, 8)]
    public string mensagem;

    public Text painelTexto;

    public void MostrarInformacao()
    {
        if (painelTexto != null)
        {
            painelTexto.text = mensagem;
        }

        Debug.Log("Totem selecionado: " + mensagem);
    }
}
