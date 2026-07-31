using UnityEngine;
using UnityEngine.InputSystem;

public class Vela : MonoBehaviour
{
    public GameObject Circle_A;
    public GameObject Circle_B;
    public GameObject Circle_C;
    public float tiempoProteccionInicio = 1f;

    [SerializeField] Camera cam;

    [Header("Movimiento")]
    public float suavizado = 12f;

    [Header("Temblor")]
    public float intensidadTemblor = 0.03f;

    [Header("Deformacion")]
    public float fuerzaInclinacion = 20f;
    public float maxRotacion = 12f;

    [Header("Apagado por Movimiento")]
    public float velocidadEncogimiento = 10f;
    public float velocidadApagado = 18f;

    private bool apagada = false;

    private bool apagandose = false;
    private float temporizadorApagado = 0f;

    private Vector3 posicionAnterior;

    void Start()
    {
        posicionAnterior = transform.position;
    }

    void Update()
    {
        Vector2 screenPos = Mouse.current.position.ReadValue();

        Vector3 targetWorldPos = new Vector3(
            screenPos.x,
            screenPos.y,
            Mathf.Abs(cam.transform.position.z));

        Vector3 mousePos =
            cam.ScreenToWorldPoint(targetWorldPos);

        mousePos.z = 0f;

        float ruidoX =
            Mathf.Sin(Time.time * 12f) *
            intensidadTemblor;

        float ruidoY =
            Mathf.Cos(Time.time * 9f) *
            intensidadTemblor;

        mousePos += new Vector3(
            ruidoX,
            ruidoY,
            0);

        transform.position =
            Vector3.Lerp(
                transform.position,
                mousePos,
                Time.deltaTime * suavizado);
        if (Time.time < 0.5f)
        {
            posicionAnterior = transform.position;
            return;
        }

        Vector3 velocidad =
            (transform.position - posicionAnterior)
            / Time.deltaTime;

        float velocidadTotal =
            velocidad.magnitude;
        if (Time.time > tiempoProteccionInicio &&
            !apagada &&
            !apagandose &&
            velocidadTotal >= velocidadApagado)
        {
            apagandose = true;
            temporizadorApagado = 0f;
        }

        if (apagandose)
        {
            temporizadorApagado += Time.deltaTime;

            float sacudida =
                Mathf.Sin(
                    Time.time * 40f) * 15f;

            transform.rotation =
                Quaternion.Euler(
                    0,
                    0,
                    sacudida);

            transform.localScale =
                Vector3.Lerp(
                    transform.localScale,
                    new Vector3(
                        0.02f,
                        0.25f,
                        1f),
                    Time.deltaTime * 15f);

            if (temporizadorApagado >= 0.25f)
            {
                apagada = true;

                Circle_A.SetActive(false);
                Circle_B.SetActive(false);
                Circle_C.SetActive(false);
            }

            return;
        }

        posicionAnterior = transform.position;

        float factorApagado =
          Mathf.InverseLerp(
              velocidadEncogimiento,
              velocidadApagado,
              velocidadTotal);

        factorApagado =
            Mathf.Clamp01(
                factorApagado);

        float escalaBaseX =
            1f +
            (Mathf.PerlinNoise(
                Time.time * 2f,
                0f) - 0.5f) * 0.04f;

        float escalaBaseY =
            1f +
            (Mathf.PerlinNoise(
                0f,
                Time.time * 2f) - 0.5f) * 0.08f;

        float escalaX =
            Mathf.Lerp(
                escalaBaseX,
                0.15f,
                factorApagado);

        float escalaY =
            Mathf.Lerp(
                escalaBaseY,
                0.03f,
                factorApagado);

        transform.localScale =
            new Vector3(
                escalaX,
                escalaY,
                1f);

        float rotacionMovimiento =
            -Mathf.Clamp(
                velocidad.x / fuerzaInclinacion,
                -maxRotacion,
                maxRotacion);

        float rotacionRuido =
            (Mathf.PerlinNoise(
                Time.time,
                5f) - 0.5f) * 3f;

        float rotacionFinal =
            rotacionMovimiento +
            rotacionRuido;

        transform.rotation =
            Quaternion.Lerp(
                transform.rotation,
                Quaternion.Euler(
                    0,
                    0,
                    rotacionFinal),
                Time.deltaTime * 8f);
    }
}