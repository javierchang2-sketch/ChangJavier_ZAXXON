using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    // =========================================================================
    // CONFIGURACIÓN DE MOVIMIENTO Y NAVEGACIÓN
    // =========================================================================
    [Header("Parámetros de Movimiento")]
    [SerializeField] public float speed = 30f; // Velocidad de desplazamiento de la nave
    [SerializeField] private Vector2 moveLimits = new Vector2(8f, 4.5f); // Limites horizontales (X) y verticales (Y) de la pantalla

    [Header("Inclinación Visual (Tilt)")]
    [SerializeField] private float bankAngleX = 15f; // Grados de inclinación hacia arriba/abajo (Pitch)
    [SerializeField] private float bankAngleZ = 20f; // Grados de inclinación hacia los lados (Roll)
    [SerializeField] private float bankSpeed = 5f;   // Velocidad de respuesta para suavizar el giro

    // =========================================================================
    // CONFIGURACIÓN DE SALUD, DAÑO E INVULNERABILIDAD
    // =========================================================================
    [Header("Sistema de Salud y Vida")]
    [SerializeField] private float maxHealth = 100f;       // Vida máxima del jugador
    [SerializeField] private float currentHealth;          // Vida actual durante la partida
    [SerializeField] private float enemyDamage = 20f;      // Cantidad de vida que resta un enemigo
    [SerializeField] private float obstacleDamage = 10f;   // Cantidad de vida que resta un obstáculo

    [Header("Invulnerabilidad")]
    [SerializeField] private float invulnerabilityDuration = 1.5f; // Tiempo (en segundos) que el jugador es inmune tras recibir un golpe
    [SerializeField] private float blinkInterval = 0.1f;           // Tiempo (en segundos) entre cada encendido y apagado de la nave al parpadear
    private bool isInvulnerable = false;                           // Estado que indica si la nave está en periodo de inmunidad

    [Header("Efectos Visuales (Opcionales)")]
    [SerializeField] private GameObject explosionPrefab; // Prefab con efecto de partículas para la destrucción final
    [SerializeField] private GameObject hitEffectPrefab;  // Prefab con efecto visual para un impacto que no destruye la nave

    // VARIABLES INTERNAS DE CONTROL
    private Vector2 inputVector;            // Guarda la dirección introducida por el usuario
    private Renderer[] playerRenderers;     // Guardará todos los renderizadores (mallas 3D) de la nave para poder ocultarlos al parpadear

    // =========================================================================
    // INICIALIZACIÓN
    // =========================================================================
    private void Awake()
    {
        // Establecemos la vida inicial al valor máximo configurado
        currentHealth = maxHealth;

        // Obtenemos todos los componentes Renderer (visuales) de la nave y sus objetos hijos
        // Esto permite hacer parpadear modelos 3D complejos compuestos por varias piezas
        playerRenderers = GetComponentsInChildren<Renderer>();
    }

    // SISTEMA DE INPUT (NUEVO INPUT SYSTEM DE UNITY)
    // Lee los datos de dirección (stick analógico / teclado) enviados por la acción OnMove
    public void OnMove(InputValue value)
    {
        inputVector = value.Get<Vector2>();
    }

    // =========================================================================
    // BUCLE PRINCIPAL DEL JUEGO (CÁLCULO DE MOVIMIENTO Y GIRO)
    // =========================================================================
    void Update()
    {
        MovePlayer();
        RotatePlayer();
    }

    private void MovePlayer()
    {
        // Calculamos el desplazamiento según la entrada del usuario, la velocidad y el tiempo transcurrido
        Vector3 movement = new Vector3(inputVector.x, inputVector.y, 0f) * speed * Time.deltaTime;

        // Determinamos la posición teórica a la que se movería la nave
        Vector3 targetPosition = transform.position + movement;

        // LÍMITES DE PANTALLA: Con Mathf.Clamp evitamos que la nave salga de los márgenes de la cámara
        targetPosition.x = Mathf.Clamp(targetPosition.x, -moveLimits.x, moveLimits.x);
        targetPosition.y = Mathf.Clamp(targetPosition.y, -moveLimits.y, moveLimits.y);

        // Aplicamos la posición final ya restringida al transform de la nave
        transform.position = targetPosition;
    }

    private void RotatePlayer()
    {
        // INCLINACIÓN VISUAL (TILT): Calculamos la rotación deseada según la dirección del movimiento
        float targetPitch = -inputVector.y * bankAngleX;
        float targetRoll = -inputVector.x * bankAngleZ;

        // Convertimos los ángulos de rotación en una estructura Quaternion
        Quaternion targetRotation = Quaternion.Euler(targetPitch, 0f, targetRoll);

        // SUAVIZADO DE ROTACIÓN: Interpolamos suavemente entre la rotación actual y la deseada
        transform.localRotation = Quaternion.Lerp(transform.localRotation, targetRotation, Time.deltaTime * bankSpeed);
    }

    // =========================================================================
    // DETECCIÓN DE COLISIONES
    // =========================================================================
    private void OnTriggerEnter(Collider other)
    {
        // Si la nave se encuentra en estado de invulnerabilidad, ignoramos la colisión por completo
        if (isInvulnerable) return;

        // Verificamos el tipo de objeto detectado mediante su etiqueta (Tag)
        if (other.CompareTag("Enemy"))
        {
            // Aplicamos el daño correspondiente a un enemigo
            TakeDamage(enemyDamage, other.gameObject);
        }
        else if (other.CompareTag("Obstacle"))
        {
            // Aplicamos el daño correspondiente a un obstáculo
            TakeDamage(obstacleDamage, other.gameObject);
        }
    }

    // =========================================================================
    // LÓGICA DE DAÑO Y VIDA
    // =========================================================================
    private void TakeDamage(float damage, GameObject target)
    {
        // Restamos el daño a la vida actual
        currentHealth -= damage;
        Debug.Log("¡Colisión con " + target.name + "! Vida restante: " + currentHealth + " HP");

        // Si tenemos asignado un efecto visual de impacto, lo instanciamos en el punto del choque
        if (hitEffectPrefab != null)
        {
            Instantiate(hitEffectPrefab, target.transform.position, Quaternion.identity);
        }

        // Destruimos inmediatamente el objeto enemigo u obstáculo que chocó contra el jugador
        Destroy(target);

        // Comprobamos si la vida se ha agotado por completo
        if (currentHealth <= 0f)
        {
            // Si la vida es cero o menor, se activa el proceso de muerte
            Die();
        }
        else
        {
            // Si el jugador sigue vivo, iniciamos la rutina de invulnerabilidad temporal y parpadeo
            StartCoroutine(InvulnerabilityRoutine());
        }
    }

    // MÉTODOS DE DESTRUCCIÓN DEL JUGADOR
    private void Die()
    {
        Debug.Log("¡El jugador ha sido destruido!");

        // Si hay asignado un Prefab de explosión final, lo creamos en la ubicación de la nave
        if (explosionPrefab != null)
        {
            Instantiate(explosionPrefab, transform.position, Quaternion.identity);
        }

        // Destruimos el objeto del jugador de la escena
        Destroy(gameObject);
    }

    // =========================================================================
    // RUTINA DE INVULNERABILIDAD Y PARPADEO (CORRUTINA)
    // =========================================================================
    private IEnumerator InvulnerabilityRoutine()
    {
        // Activamos la bandera para evitar recibir daño mientras dura la corrutina
        isInvulnerable = true;
        float elapsed = 0f; // Contador del tiempo transcurrido

        // Repetimos el parpadeo mientras el tiempo transcurrido no supere la duración establecida
        while (elapsed < invulnerabilityDuration)
        {
            // Desactivamos la visibilidad de la nave
            SetRenderersEnabled(false);
            yield return new WaitForSeconds(blinkInterval); // Esperamos el tiempo de intervalo

            // Activamos la visibilidad de la nave
            SetRenderersEnabled(true);
            yield return new WaitForSeconds(blinkInterval); // Esperamos el tiempo de intervalo

            // Sumamos el tiempo consumido en una secuencia completa de apagado/encendido
            elapsed += blinkInterval * 2f;
        }

        // Nos aseguramos de que la nave quede visible al finalizar la invulnerabilidad
        SetRenderersEnabled(true);
        // Desactivamos el estado de inmunidad para volver a recibir daño
        isInvulnerable = false;
    }

    // MÉTODO AUXILIAR PARA ACTIVAR/DESACTIVAR EL VISUAL DE LA NAVE
    private void SetRenderersEnabled(bool enabled)
    {
        // Recorremos todos los renderizadores encontrados en el objeto y sus hijos
        foreach (Renderer rend in playerRenderers)
        {
            // Verificamos que el objeto siga existiendo antes de cambiar su estado
            if (rend != null)
            {
                rend.enabled = enabled;
            }
        }
    }
}