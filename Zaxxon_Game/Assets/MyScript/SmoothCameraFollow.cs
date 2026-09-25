using UnityEngine;

public class SmoothCameraFollow : MonoBehaviour
{
    [Header("Objetivo a Seguir")]
    public Transform target;

    [Header("Parámetros de Seguimiento")]
    public Vector3 offset = new Vector3(-12f, 2f, 0f);
    public float smoothSpeed = 5f;

    void Start()
    {
        // Coloca la cámara en la posición exacta del offset al arrancar el juego
        if (target != null)
        {
            transform.position = target.position + offset;
        }
    }

    void LateUpdate()
    {
        if (target == null) return;

        Vector3 desiredPosition = target.position + offset;
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);
        transform.position = smoothedPosition;
    }
}