using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuController : MonoBehaviour
{
    [Header("Paneles")]
    [SerializeField] private GameObject panelMenu;
    [SerializeField] private GameObject panelAjustes;

    [Header("Sliders de Volumen")]
    [SerializeField] private Slider sliderMusica;
    [SerializeField] private Slider sliderSFX;

    [Header("Escena del Juego")]
    [SerializeField] private string nombreEscenaJuego = "Game_Zaxxon";

    private const string KEY_MUSICA = "VolumenMusica";
    private const string KEY_SFX = "VolumenSFX";

    void Start()
    {
        // Al empezar: mostramos el menú principal y ocultamos ajustes
        if (panelMenu != null) panelMenu.SetActive(true);
        if (panelAjustes != null) panelAjustes.SetActive(false);

        // Cargar valores guardados en PlayerPrefs (si no hay, pone 1f = máximo)
        float volMusica = PlayerPrefs.GetFloat(KEY_MUSICA, 1f);
        float volSFX = PlayerPrefs.GetFloat(KEY_SFX, 1f);

        if (sliderMusica != null)
        {
            sliderMusica.value = volMusica;
            sliderMusica.onValueChanged.AddListener(CambiarVolumenMusica);
        }

        if (sliderSFX != null)
        {
            sliderSFX.value = volSFX;
            sliderSFX.onValueChanged.AddListener(CambiarVolumenSFX);
        }
    }

    public void Jugar()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(nombreEscenaJuego);
    }

    public void AbrirAjustes()
    {
        if (panelMenu != null) panelMenu.SetActive(false);
        if (panelAjustes != null) panelAjustes.SetActive(true);
    }

    public void VolverAlMenu()
    {
        if (panelAjustes != null) panelAjustes.SetActive(false);
        if (panelMenu != null) panelMenu.SetActive(true);
    }

    public void Salir()
    {
        Debug.Log("Saliendo del juego...");
        Application.Quit();
    }

    public void CambiarVolumenMusica(float valor)
    {
        PlayerPrefs.SetFloat(KEY_MUSICA, valor);
        PlayerPrefs.Save();
    }

    public void CambiarVolumenSFX(float valor)
    {
        PlayerPrefs.SetFloat(KEY_SFX, valor);
        PlayerPrefs.Save();
    }
}