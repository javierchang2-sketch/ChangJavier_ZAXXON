using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Parámetros de Movimiento")]
    [SerializeField] private float speed = 10f;
    [SerializeField] private Vector2 moveLimits = new Vector2(8f, 4.5f);

    [Header("Inclinación Visual (Tilt)")]
    [SerializeField] private float bankAngleX = 15f;
    [SerializeField] private float bankAngleZ = 20f;
    [SerializeField] private float bankSpeed = 5f;

    private Vector2 inputVector;

    // Recibe el Input de las teclas o stick del gamepad
    public void OnMove(InputValue value)
    {
        inputVector = value.Get<Vector2>();
    }

    void Update()
    {
        MovePlayer();
        RotatePlayer();
    }

    private void MovePlayer()
    {
        // Se mueve en X (izquierda/derecha) y en Y (arriba/abajo) en espacio global
        Vector3 movement = new Vector3(inputVector.x, inputVector.y, 0f) * speed * Time.deltaTime;

        // Sumamos directamente a la posición global
        Vector3 targetPosition = transform.position + movement;

        // Limita el movimiento dentro de la pantalla / zona mediante el muro invisible
        targetPosition.x = Mathf.Clamp(targetPosition.x, -moveLimits.x, moveLimits.x);
        targetPosition.y = Mathf.Clamp(targetPosition.y, -moveLimits.y, moveLimits.y);

        transform.position = targetPosition;
    }

    private void RotatePlayer()
    {
        // Inclinación visual (Pitch y Roll) sobre la orientación base
        float targetPitch = -inputVector.y * bankAngleX;
        float targetRoll = -inputVector.x * bankAngleZ;

        Quaternion targetRotation = Quaternion.Euler(targetPitch, 0f, targetRoll);
        transform.localRotation = Quaternion.Lerp(transform.localRotation, targetRotation, Time.deltaTime * bankSpeed);
    }
}
