using UnityEngine;

public class ObstacleMovement : MonoBehaviour
{
    private Transform playerTransform;
    private PlayerController playerScript;
    private bool scored = false;

    void Start()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            playerTransform = player.transform;
            playerScript = player.GetComponent<PlayerController>();
        }
    }

    void Update()
    {
        if (playerTransform == null || playerScript == null) return;

        // Se mueve hacia el jugador a la velocidad de la nave
        transform.Translate(Vector3.back * playerScript.speed * Time.deltaTime, Space.World);

        // Si ya ha rebasado al jugador, suma 1 y se destruye
        if (!scored && transform.position.z < playerTransform.position.z - 20f)
        {
            scored = true;
            playerScript.AddScore(1);
            Destroy(gameObject);
        }
    }
}