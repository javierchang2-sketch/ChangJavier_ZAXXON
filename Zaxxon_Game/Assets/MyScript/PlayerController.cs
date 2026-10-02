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

    // SISTEMA DE INPUT: Lee los datos de dirección (stick analógico / cursores) de forma fluida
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
        // Movimiento en los ejes X e Y escalado por velocidad y tiempo
        Vector3 movement = new Vector3(inputVector.x, inputVector.y, 0f) * speed * Time.deltaTime;

        // Calculamos la posición deseada antes de aplicar las restricciones
        Vector3 targetPosition = transform.position + movement;

        // LÍMITES DE PANTALLA: Restringe el movimiento del jugador dentro de los "muros invisibles" en X e Y
        targetPosition.x = Mathf.Clamp(targetPosition.x, -moveLimits.x, moveLimits.x);
        targetPosition.y = Mathf.Clamp(targetPosition.y, -moveLimits.y, moveLimits.y);

        transform.position = targetPosition;
    }

    private void RotatePlayer()
    {
        // INCLINACIÓN VISUAL (TILT): Calcula el cabeceo (Pitch) y pandeo (Roll) según la dirección de movimiento
        float targetPitch = -inputVector.y * bankAngleX;
        float targetRoll = -inputVector.x * bankAngleZ;

        // SUAVIZADO DE ROTACIÓN: Aplica Quaternion.Lerp para realizar un giro fluido al desplazarse
        Quaternion targetRotation = Quaternion.Euler(targetPitch, 0f, targetRoll);
        transform.localRotation = Quaternion.Lerp(transform.localRotation, targetRotation, Time.deltaTime * bankSpeed);
    }
}