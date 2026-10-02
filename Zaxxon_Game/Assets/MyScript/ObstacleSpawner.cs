using System.Collections;
using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    // ARRAY DE PREFABS: Guarda la lista de modelos de obstáculos/enemigos que pueden salir
    [SerializeField] private GameObject[] obstaclePrefabs;

    // DISTANCIA: Separación deseada entre un obstáculo y el siguiente (en metros)
    [SerializeField] private float distanceBetweenObstacles = 20f;

    // VELOCIDAD: La velocidad a la que se van a mover los obstáculos
    [SerializeField] private float obstacleSpeed = 10f;

    // DISTANCIA DE APARICIÓN: Cuán lejos por delante de la nave van a nacer
    [SerializeField] private float spawnDistanceZ = 40f;

    // LÍMITES EN PANTALLA: Rango de posiciones aleatorias a lo ancho (X) y alto (Y)
    [SerializeField] private Vector2 spawnLimitsX = new Vector2(-40f, 40f);
    [SerializeField] private Vector2 spawnLimitsY = new Vector2(-20f, 20f);

    // REFERENCIA AL JUGADOR: Para saber la posición actual de la nave en el mapa
    [SerializeField] private Transform playerTransform;

    // Start se ejecuta automáticamente una sola vez cuando empieza el juego
    void Start()
    {
        // Iniciamos la Corrutina del generador para que empiece a funcionar el bucle de apariciones
        StartCoroutine(SpawnRoutine());
    }

    // CORRUTINA: Usamos 'IEnumerator' porque es una función especial que puede pausar su ejecución
    private IEnumerator SpawnRoutine()
    {
        // Bucle 'while (true)' para que el generador no pare nunca mientras dure la partida
        while (true)
        {
            // FÓRMULA MATEMÁTICA: Tiempo = Distancia / Velocidad
            // Calculamos cuántos segundos hay que esperar entre un obstáculo y otro para mantener una distancia constante
            float spawnInterval = distanceBetweenObstacles / obstacleSpeed;

            // PAUSA: 'yield return new WaitForSeconds' le dice a Unity que "congele" esta función
            // durante los segundos calculados, sin congelar el resto del juego
            yield return new WaitForSeconds(spawnInterval);

            // Una vez terminada la espera, llamamos al método que creará el obstáculo
            SpawnObstacle();
        }
    }

    // MÉTODOS: Esta función se encarga de elegir un prefab y colocarlo en la escena
    private void SpawnObstacle()
    {
        // SEGURIDAD: Si no asignamos prefabs o el jugador en el Inspector, no hace nada para evitar fallos
        if (obstaclePrefabs == null || obstaclePrefabs.Length == 0 || playerTransform == null) return;

        // ARRAY: Elegimos una posición aleatoria dentro de nuestro Array de prefabs
        int randomIndex = Random.Range(0, obstaclePrefabs.Length);
        GameObject selectedPrefab = obstaclePrefabs[randomIndex];

        // POSICIÓN: Calculamos coordenadas aleatorias en X e Y por delante del jugador (en Z)
        float randomX = Random.Range(spawnLimitsX.x, spawnLimitsX.y);
        float randomY = Random.Range(spawnLimitsY.x, spawnLimitsY.y);
        Vector3 spawnPosition = new Vector3(randomX, randomY, playerTransform.position.z + spawnDistanceZ);

        // INSTANCIAR: Creamos el objeto en la posición calculada
        Instantiate(selectedPrefab, spawnPosition, Quaternion.identity);
    }
}