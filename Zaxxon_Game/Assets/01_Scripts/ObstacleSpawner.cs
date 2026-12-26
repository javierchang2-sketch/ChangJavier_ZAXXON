using System.Collections;
using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    // ARRAY DE PREFABS: Guarda la lista de modelos de obstáculos/enemigos que pueden salir
    [SerializeField] private GameObject[] obstaclePrefabs;

    // DISTANCIA: Separación deseada entre un obstáculo y el siguiente (en metros)
    [SerializeField] private float distanceBetweenObstacles = 15f;

    // VELOCIDAD: La velocidad a la que se van a mover los obstáculos
    [SerializeField] private float obstacleSpeed = 40f;

    // DISTANCIA DE APARICIÓN: Cuán lejos por delante de la nave van a nacer durante el juego
    [SerializeField] private float spawnDistanceZ = 400f;

    // POBLACIÓN INICIAL: Cantidad de enemigos intermedios al pulsar Play y su rango en Z
    [SerializeField] private int initialCount = 15;
    [SerializeField] private float initialDistanceSpan = 280f;

    // LÍMITES EN PANTALLA: Rango de posiciones aleatorias a lo ancho (X) y alto (Y)
    [SerializeField] private Vector2 spawnLimitsX = new Vector2(-50f, 50f);
    [SerializeField] private Vector2 spawnLimitsY = new Vector2(-30f, 30f);

    // REFERENCIA AL JUGADOR: Para saber la posición actual de la nave en el mapa
    [SerializeField] private Transform playerTransform;

    // Start se ejecuta automáticamente una sola vez cuando empieza el juego
    void Start()
    {
        // 1. POBLAMOS EL MEDIO: Creamos la tanda de enemigos intermedios nada más pulsar Play
        SpawnInitialObstacles();

        // 2. CORRUTINA CONTINUA: Iniciamos el generador para que siga creando enemigos sobre la marcha
        StartCoroutine(SpawnRoutine());
    }

    // MÉTODO NUEVO: Crea los enemigos intermedios en el espacio entre la nave y el fondo
    private void SpawnInitialObstacles()
    {
        // SEGURIDAD: Si no hay prefabs o jugador asignados, no ejecuta
        if (obstaclePrefabs == null || obstaclePrefabs.Length == 0 || playerTransform == null) return;

        // BUCLE FOR: Repite la creación 'initialCount' veces
        for (int i = 0; i < initialCount; i++)
        {
            // Distancia entre cada uno de los enemigos iniciales
            float step = initialDistanceSpan / initialCount;

            // Posición Z con margen de seguridad (+280f) para que no nazcan encima de la nave
            float zPos = playerTransform.position.z + 280f + (i * step);

            // Creamos el enemigo en esa coordenada Z
            SpawnObstacleAtPosition(zPos);
        }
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

            // Una vez terminada la espera, llamamos al método que creará el obstáculo a lo lejos
            SpawnObstacleAtPosition(playerTransform.position.z + spawnDistanceZ);
        }
    }

    // MÉTODOS: Esta función se encarga de elegir un prefab y colocarlo en la escena en una coordenada Z dada
    private void SpawnObstacleAtPosition(float zPosition)
    {
        // SEGURIDAD: Si no asignamos prefabs o el jugador en el Inspector, no hace nada para evitar fallos
        if (obstaclePrefabs == null || obstaclePrefabs.Length == 0 || playerTransform == null) return;

        // ARRAY: Elegimos una posición aleatoria dentro de nuestro Array de prefabs
        int randomIndex = Random.Range(0, obstaclePrefabs.Length);
        GameObject selectedPrefab = obstaclePrefabs[randomIndex];

        // POSICIÓN: Calculamos coordenadas aleatorias en X e Y dentro de los límites
        float randomX = Random.Range(spawnLimitsX.x, spawnLimitsX.y);
        float randomY = Random.Range(spawnLimitsY.x, spawnLimitsY.y);
        Vector3 spawnPosition = new Vector3(randomX, randomY, zPosition);

        // INSTANCIAR: Creamos el objeto en la posición calculada
        Instantiate(selectedPrefab, spawnPosition, Quaternion.identity);
    }
}