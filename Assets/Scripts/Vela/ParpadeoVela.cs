using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.InputSystem;

public class ParpadeoVela : MonoBehaviour
{
    [Header("Luces")]
    public Light2D luzPrincipal;
    public Light2D luzHalo;

    [Header("Intensidad")]
    public float intensidadNormal = 2.8f;
    public float intensidadMinima = 0.5f;
    public float tiempoQuieto = 3f;

    [Header("Radio")]
    public float radioBase = 1.7f;
    public float variacionRadio = 0.12f;

    private float temporizador;

    void Update()
    {
        Vector2 velocidadMouse =
            Mouse.current.delta.ReadValue();

        if (velocidadMouse.magnitude > 0.1f)
            temporizador = 0;
        else
            temporizador += Time.deltaTime;

        float intensidadObjetivo = intensidadNormal;

        if (temporizador >= tiempoQuieto)
            intensidadObjetivo = intensidadMinima;

        float ruido =
            Mathf.PerlinNoise(
                Time.time * 1.8f,
                0f);

        float intensidadFinal =
            intensidadObjetivo +
            (ruido - 0.5f) * 0.4f;

        luzPrincipal.intensity =
            Mathf.Lerp(
                luzPrincipal.intensity,
                intensidadFinal,
                Time.deltaTime * 3f);
        float pulsoRadio =
            Mathf.PerlinNoise(
                Time.time * 1.4f,
                20f);

        float radioObjetivo =
            radioBase +
            (pulsoRadio - 0.5f) * 0.25f;

        luzPrincipal.pointLightOuterRadius =
            Mathf.Lerp(
                luzPrincipal.pointLightOuterRadius,
                radioObjetivo,
                Time.deltaTime * 3f);

        luzHalo.intensity =
            Mathf.Lerp(
                luzHalo.intensity,
                intensidadFinal * 0.12f,
                Time.deltaTime * 3f);
    }
}