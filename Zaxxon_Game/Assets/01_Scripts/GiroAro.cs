using UnityEngine;

public class GiroAro : MonoBehaviour
{
    [Header("Velocidad de giro en cada eje (grados por segundo)")]
    public Vector3 velocidadGiro = new Vector3(0f, 60f, 0f);

    void Update()
    {
        transform.Rotate(velocidadGiro * Time.deltaTime);
    }
}