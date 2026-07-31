using UnityEngine;
using UnityEngine.Rendering.Universal;

public class ParpadeoVelaM : MonoBehaviour
{
    public Light2D luzPrincipal;
    public Light2D luzHalo;

    [Header("Intensidad")]
    public float intensidadBase = 2.8f;
    public float variacion = 0.25f;

    [Header("Radio")]
    public float radioBase = 1.7f;
    public float variacionRadio = 0.12f;

    void Update()
    {
        float ruido =
            Mathf.PerlinNoise(
                Time.time * 1.8f,
                0f);

        float intensidad =
            intensidadBase +
            (ruido - 0.5f) * variacion;

        luzPrincipal.intensity =
            Mathf.Lerp(
                luzPrincipal.intensity,
                intensidad,
                Time.deltaTime * 3f);

        float ruidoRadio =
            Mathf.PerlinNoise(
                Time.time * 1.3f,
                20f);

        float radio =
            radioBase +
            (ruidoRadio - 0.5f) * variacionRadio;

        luzPrincipal.pointLightOuterRadius =
            Mathf.Lerp(
                luzPrincipal.pointLightOuterRadius,
                radio,
                Time.deltaTime * 3f);

        luzHalo.intensity =
            Mathf.Lerp(
                luzHalo.intensity,
                intensidad * 0.12f,
                Time.deltaTime * 3f);
    }
}