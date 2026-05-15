using UnityEngine;

/// <summary>
/// Movimento simples para testar a cena no PC.
/// Use WASD para mover e mouse para olhar.
/// Este script pode ser colocado no objeto Player ou Camera Rig.
/// </summary>
public class SimplePCMovement : MonoBehaviour
{
    public float moveSpeed = 3.0f;
    public float mouseSensitivity = 2.0f;

    private float rotationX = 0f;

    void Update()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        Vector3 direction = transform.right * horizontal + transform.forward * vertical;
        direction.y = 0f;
        transform.position += direction * moveSpeed * Time.deltaTime;

        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        rotationX -= mouseY;
        rotationX = Mathf.Clamp(rotationX, -70f, 70f);

        transform.Rotate(Vector3.up * mouseX);
    }
}
