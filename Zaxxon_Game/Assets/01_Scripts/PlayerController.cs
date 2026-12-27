using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class PlayerController : MonoBehaviour
{
    [Header("Movimiento")]
    [SerializeField] public float speed = 60f;
    [SerializeField] private Vector2 moveLimits = new Vector2(8f, 4.5f);

    [Header("Inclinacion")]
    [SerializeField] private float bankAngleX = 15f;
    [SerializeField] private float bankAngleZ = 20f;
    [SerializeField] private float bankSpeed = 5f;

    [Header("Vida y Escudo")]
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float currentHealth;
    [SerializeField] private float maxShield = 50f;
    [SerializeField] private float currentShield;
    [SerializeField] private float enemyDamage = 20f;
    [SerializeField] private float obstacleDamage = 10f;

    [Header("HUD")]
    [SerializeField] private Image healthBarFill;
    [SerializeField] private Image shieldBarFill;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private string menuSceneName = "Menu_Principal";

    private int currentScore = 0;
    private bool isDead = false;

    [Header("Invulnerabilidad")]
    [SerializeField] private float invulnerabilityDuration = 1.5f;
    [SerializeField] private float blinkInterval = 0.1f;
    private bool isInvulnerable = false;

    [Header("Efectos")]
    [SerializeField] private GameObject explosionPrefab;
    [SerializeField] private GameObject hitEffectPrefab;

    private Vector2 inputVector;
    private Renderer[] playerRenderers;

    // Inicializa valores, oculta el Game Over y prepara la interfaz
    private void Awake()
    {
        Time.timeScale = 1f;
        currentHealth = maxHealth;
        currentShield = maxShield;
        currentScore = 0;
        isDead = false;

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        UpdateHealthUI();
        if (scoreText != null)
            scoreText.text = "Enemies Dodged: 0";

        playerRenderers = GetComponentsInChildren<Renderer>();
    }

    // Recoge la entrada del jugador desde el Input System
    public void OnMove(InputValue value)
    {
        inputVector = value.Get<Vector2>();
    }

    // Actualiza el movimiento y la inclinación mientras la nave siga viva
    void Update()
    {
        if (isDead) return;

        MovePlayer();
        RotatePlayer();
    }

    // Desplaza la nave dentro de los límites de la pantalla
    private void MovePlayer()
    {
        Vector3 movement = new Vector3(inputVector.x, inputVector.y, 0f) * speed * Time.deltaTime;
        Vector3 targetPosition = transform.position + movement;

        targetPosition.x = Mathf.Clamp(targetPosition.x, -moveLimits.x, moveLimits.x);
        targetPosition.y = Mathf.Clamp(targetPosition.y, -moveLimits.y, moveLimits.y);

        transform.position = targetPosition;
    }

    // Inclina la nave suavemente según la dirección del movimiento
    private void RotatePlayer()
    {
        float targetPitch = -inputVector.y * bankAngleX;
        float targetRoll = -inputVector.x * bankAngleZ;

        Quaternion targetRotation = Quaternion.Euler(targetPitch, 0f, targetRoll);
        transform.localRotation = Quaternion.Lerp(transform.localRotation, targetRotation, Time.deltaTime * bankSpeed);
    }

    // Detecta colisiones con enemigos y obstáculos
    private void OnTriggerEnter(Collider other)
    {
        if (isInvulnerable || isDead) return;

        if (other.CompareTag("Enemy"))
        {
            TakeDamage(enemyDamage, other.gameObject);
        }
        else if (other.CompareTag("Obstacle"))
        {
            TakeDamage(obstacleDamage, other.gameObject);
        }
    }

    // Aplica el daño primero al escudo y después a la vida
    private void TakeDamage(float damage, GameObject target)
    {
        if (currentShield > 0f)
        {
            if (currentShield >= damage)
            {
                currentShield -= damage;
                damage = 0f;
            }
            else
            {
                damage -= currentShield;
                currentShield = 0f;
            }
        }

        if (damage > 0f)
        {
            currentHealth -= damage;
            if (currentHealth < 0f) currentHealth = 0f;
        }

        UpdateHealthUI();

        if (hitEffectPrefab != null)
            Instantiate(hitEffectPrefab, target.transform.position, Quaternion.identity);

        // Destruye el objeto padre completo (cuerpo + aros)
        Destroy(target.transform.root.gameObject);

        if (currentHealth <= 0f)
            Die();
        else
            StartCoroutine(InvulnerabilityRoutine());
    }

    // Actualiza el tamaño visual de las barras de vida y escudo
    private void UpdateHealthUI()
    {
        if (healthBarFill != null)
            healthBarFill.rectTransform.localScale = new Vector3(currentHealth / maxHealth, 1f, 1f);

        if (shieldBarFill != null)
            shieldBarFill.rectTransform.localScale = new Vector3(currentShield / maxShield, 1f, 1f);
    }

    // Suma puntos al contador y lo refleja en pantalla
    public void AddScore(int amount)
    {
        if (isDead) return;

        currentScore += amount;

        if (scoreText != null)
            scoreText.text = "Enemies Dodged: " + currentScore;
    }

    // Gestiona la muerte del jugador, muestra el panel de Game Over y pausa el juego
    private void Die()
    {
        isDead = true;

        if (explosionPrefab != null)
            Instantiate(explosionPrefab, transform.position, Quaternion.identity);

        SetRenderersEnabled(false);

        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        Time.timeScale = 0f;
    }

    // Reanuda el tiempo y recarga la escena actual
    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // Reanuda el tiempo y carga la escena del menú principal
    public void GoToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(menuSceneName);
    }

    // Activa la invulnerabilidad temporal con efecto de parpadeo tras recibir daño
    private IEnumerator InvulnerabilityRoutine()
    {
        isInvulnerable = true;
        float elapsed = 0f;

        while (elapsed < invulnerabilityDuration)
        {
            SetRenderersEnabled(false);
            yield return new WaitForSeconds(blinkInterval);

            SetRenderersEnabled(true);
            yield return new WaitForSeconds(blinkInterval);

            elapsed += blinkInterval * 2f;
        }

        SetRenderersEnabled(true);
        isInvulnerable = false;
    }

    // Activa o desactiva todos los renderers de la nave
    private void SetRenderersEnabled(bool enabled)
    {
        foreach (Renderer rend in playerRenderers)
        {
            if (rend != null)
                rend.enabled = enabled;
        }
    }
}