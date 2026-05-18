using UnityEngine;

/// <summary>
/// Movimentação simples no PC para testar a cena sem precisar de óculos VR.
/// Use no GameObject da câmera (Main Camera) caso queira navegar livremente
/// pelo museu antes de configurar o XR Origin.
/// 
/// Controles:
///   - WASD: andar
///   - Mouse: olhar ao redor
///   - Espaço: subir | Shift: descer
///   - ESC: liberar/travar cursor
/// </summary>
public class CameraPCMovimento : MonoBehaviour
{
    [Header("Movimento")]
    public float velocidade = 3f;
    public float sensibilidadeMouse = 2f;

    private float rotacaoX = 0f;
    private bool cursorTravado = true;

    void Start()
    {
        TravarCursor(true);
    }

    void Update()
    {
        // Toggle do cursor com ESC
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            TravarCursor(!cursorTravado);
        }

        if (!cursorTravado) return;

        // Rotação com mouse
        float mouseX = Input.GetAxis("Mouse X") * sensibilidadeMouse;
        float mouseY = Input.GetAxis("Mouse Y") * sensibilidadeMouse;

        rotacaoX -= mouseY;
        rotacaoX = Mathf.Clamp(rotacaoX, -85f, 85f);

        transform.localRotation = Quaternion.Euler(rotacaoX, 0f, 0f);
        if (transform.parent != null)
        {
            transform.parent.Rotate(Vector3.up * mouseX);
        }

        // Movimento WASD
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        Vector3 direcao = transform.right * h + transform.forward * v;

        // Subir/descer
        if (Input.GetKey(KeyCode.Space)) direcao += Vector3.up;
        if (Input.GetKey(KeyCode.LeftShift)) direcao += Vector3.down;

        transform.position += direcao * velocidade * Time.deltaTime;
    }

    void TravarCursor(bool travar)
    {
        cursorTravado = travar;
        Cursor.lockState = travar ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !travar;
    }
}