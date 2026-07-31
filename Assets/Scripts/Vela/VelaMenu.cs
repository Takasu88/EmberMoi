using UnityEngine;

public class VelaMenu : MonoBehaviour
{
    [Header("Movimiento")]
    public float intensidad = 0.02f;

    public float velocidad = 1.2f;

    [Header("Rotación")]
    public float rotacionMax = 2f;

    Vector3 posicionInicial;

    void Start()
    {
        posicionInicial = transform.localPosition;
    }

    void Update()
    {
        float x =
            Mathf.Sin(Time.time * velocidad) *
            intensidad;

        float y =
            Mathf.Cos(Time.time * velocidad * 0.8f) *
            intensidad;

        transform.localPosition =
            posicionInicial +
            new Vector3(x, y, 0);

        float rotacion =
            Mathf.Sin(Time.time * 2f) *
            rotacionMax;

        transform.localRotation =
            Quaternion.Euler(
                0,
                0,
                rotacion);

        float escala =
            1 +
            Mathf.PerlinNoise(
                Time.time,
                4) * 0.03f;

        transform.localScale =
            Vector3.one * escala;
    }
}