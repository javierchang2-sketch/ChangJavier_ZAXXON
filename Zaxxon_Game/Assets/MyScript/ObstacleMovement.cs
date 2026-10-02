using UnityEngine;

public class ObstacleMovement : MonoBehaviour
{
    // VELOCIDAD: La velocidad a la que avanza el obstáculo hacia el jugador
    [SerializeField] private float speed = 30f;

    // REFERENCIA: Guardamos la posición del jugador para saber cuándo nos ha rebasado
    private Transform playerTransform;

    void Start()
    {
        // BÚSQUEDA AUTOMÁTICA: Buscamos al jugador por su Tag "Player" en la escena
        GameObject player = GameObject.FindWithTag("Player");
        if (player != null)
        {
            playerTransform = player.transform;
        }
    }

    void Update()
    {
        // MOVIMIENTO: Movemos el obstáculo en el eje Z hacia atrás (o en la dirección deseada)
        transform.Translate(Vector3.back * speed * Time.deltaTime);

        // DESTRUCCIÓN (RETO DEL PROFE): Si el obstáculo se queda por detrás del jugador, lo eliminamos
        if (playerTransform != null && transform.position.z < playerTransform.position.z - 5f)
        {
            // Destroy elimina este objeto de la escena para liberar memoria y no saturar el juego
            Destroy(gameObject);
        }
    }
}