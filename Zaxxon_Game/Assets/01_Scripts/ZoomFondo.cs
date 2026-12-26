
using UnityEngine;

public class ZoomFondo : MonoBehaviour
{
    [SerializeField] private float zoomMinimo = 1.0f;
    [SerializeField] private float zoomMaximo = 1.08f;
    [SerializeField] private float velocidad = 0.5f;

    private RectTransform rectTransform;

    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    void Update()
    {
        // Va y vuelve suavemente en bucle infinito entre zoomMinimo y zoomMaximo
        float t = (Mathf.Sin(Time.time * velocidad) + 1f) / 2f;
        float escala = Mathf.Lerp(zoomMinimo, zoomMaximo, t);
        rectTransform.localScale = new Vector3(escala, escala, 1f);
    }
}