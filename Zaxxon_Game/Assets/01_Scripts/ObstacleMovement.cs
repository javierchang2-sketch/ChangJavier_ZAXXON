using UnityEngine;

public class ObstacleMovement : MonoBehaviour
{
    // VARIABLES DE REFERENCIA:
    // Guardamos el Transform para conocer la posición de la nave (eje Z).
    private Transform playerTransform;

    // Guardamos el script PlayerController para poder LEER su variable de velocidad (speed) en tiempo real.
    private PlayerController playerScript;

    void Start()
    {
        // 1. BÚSQUEDA AUTOMÁTICA DEL JUGADOR AL NACER EL ENEMIGO:
        // Buscamos en la escena el objeto que tenga la etiqueta (Tag) "Player".
        GameObject player = GameObject.FindWithTag("Player");

        // Verificamos si realmente hemos encontrado al jugador
        if (player != null)
        {
            // Guardamos su componente Transform (su posición, rotación y escala)
            playerTransform = player.transform;

            // Guardamos la referencia a su script PlayerController para acceder a sus datos
            playerScript = player.GetComponent<PlayerController>();
        }
        else
        {
            // Si olvidaste ponerle la etiqueta "Player" a la nave, Unity te avisará en la Consola
            Debug.LogWarning("Player object not found in the scene. Make sure it has the 'Player' tag.");
        }
    }

    void Update()
    {
        // 2. MOVIMIENTO SINCRONIZADO EN TIEMPO REAL:
        // Comprobamos que tenemos la referencia al script de la nave antes de intentar leerlo
        if (playerScript != null)
        {
            // Leemos el valor actual de 'speed' que tiene el PlayerController.
            // Si cambias la velocidad del jugador en mitad de la partida, esta variable se actualiza sola.
            float currentSpeed = playerScript.speed;

            // Movemos este obstáculo hacia atrás (hacia la nave) a la MISMA velocidad exacta del jugador.
            // Vector3.back equivale a (0, 0, -1).
            // Time.deltaTime asegura que el movimiento sea suave e independiente de los FPS de la pantalla.
            transform.Translate(Vector3.back * currentSpeed * Time.deltaTime);
        }

        // 3. LIMPIEZA Y DESTRUCCIÓN (RETO DEL PROFE):
        // Comprobamos si tenemos al jugador y si la posición en Z del obstáculo ha sobrepasado a la nave
        // (es decir, cuando el obstáculo queda a más de 5 unidades POR DETRÁS de la nave).
        if (playerTransform != null && transform.position.z < playerTransform.position.z - 10f)
        {
            // Destroy borra este objeto de la escena de Unity.
            // Esto es crucial para liberar memoria RAM y evitar que la escena se llene de objetos invisibles.
            Destroy(gameObject);
        }
    }
}