using UnityEngine;

public class SmoothCameraFollow : MonoBehaviour
{
    [Header("Objetivo a Seguir")]
    public Transform target;

    [Header("Parámetros de Seguimiento")]
    public Vector3 offset = new Vector3(0f, 0f, -12sf);
    public float smoothSpeed = 5f;

    void Start()
    {
        // Coloca la cámara en la posición exacta del offset al arrancar el juego
        if (target != null)
        {
            transform.position = target.position + offset;
        }
    }

    // Usamos LateUpdate en lugar de Update para garantizar que la cámara se mueva 
    // justo DESPUÉS de que la nave haya terminado de actualizar su posición. 
    // Esto evita tirones o temblores visuales (camera jitter) en el seguimiento.
    void LateUpdate()
    {
        if (target == null) return;

        Vector3 desiredPosition = target.position + offset;

        //función matemática encargada de calcular el camino intermedio entre el punto A (donde está la cámara ahora) y el punto B (donde quiere llegar)
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);
        transform.position = smoothedPosition;
    }
}