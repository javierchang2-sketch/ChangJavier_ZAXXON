using System.Collections;
using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    [SerializeField] private GameObject[] obstaclePrefabs;
    [SerializeField] private float distanceBetweenObstacles = 15f;

    [Header("Velocidad")]
    [SerializeField] private bool syncWithPlayerSpeed = true;
    [SerializeField] private float obstacleSpeed = 40f;

    [Header("Distancias y Cantidad")]
    [SerializeField] private float spawnDistanceZ = 800f;
    [SerializeField] private int initialCount = 20;
    [SerializeField] private float initialDistanceSpan = 300f;

    [Header("Límites en pantalla")]
    [SerializeField] private Vector2 spawnLimitsX = new Vector2(-80f, 80f);
    [SerializeField] private Vector2 spawnLimitsY = new Vector2(-45f, 45f);

    [SerializeField] private Transform playerTransform;

    private PlayerController playerController;

    void Start()
    {
        // Guardamos la referencia al PlayerController si está asignado
        if (playerTransform != null)
            playerController = playerTransform.GetComponent<PlayerController>();

        SpawnInitialObstacles();
        StartCoroutine(SpawnRoutine());
    }

    // Devuelve la velocidad del Player si la casilla está marcada, o la manual si no
    private float GetCurrentSpeed()
    {
        if (syncWithPlayerSpeed && playerController != null)
            return playerController.speed;

        return obstacleSpeed;
    }

    // Crea la tanda inicial de obstáculos repartidos por el escenario
    private void SpawnInitialObstacles()
    {
        if (obstaclePrefabs == null || obstaclePrefabs.Length == 0 || playerTransform == null) return;

        float step = initialDistanceSpan / initialCount;

        for (int i = 0; i < initialCount; i++)
        {
            float zPos = playerTransform.position.z + 280f + (i * step);
            SpawnObstacleAtPosition(zPos);
        }
    }

    // Genera nuevos obstáculos de forma continua según la distancia y velocidad
    private IEnumerator SpawnRoutine()
    {
        while (true)
        {
            float currentSpeed = GetCurrentSpeed();
            float spawnInterval = distanceBetweenObstacles / currentSpeed;

            yield return new WaitForSeconds(spawnInterval);

            if (playerTransform != null)
                SpawnObstacleAtPosition(playerTransform.position.z + spawnDistanceZ);
        }
    }

    // Elige un prefab aleatorio y lo coloca dentro de los límites X e Y
    private void SpawnObstacleAtPosition(float zPosition)
    {
        if (obstaclePrefabs == null || obstaclePrefabs.Length == 0 || playerTransform == null) return;

        GameObject selectedPrefab = obstaclePrefabs[Random.Range(0, obstaclePrefabs.Length)];
        float randomX = Random.Range(spawnLimitsX.x, spawnLimitsX.y);
        float randomY = Random.Range(spawnLimitsY.x, spawnLimitsY.y);

        Instantiate(selectedPrefab, new Vector3(randomX, randomY, zPosition), Quaternion.identity);
    }
}