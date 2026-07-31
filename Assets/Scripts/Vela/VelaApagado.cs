using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class VelaApagado : MonoBehaviour
{
    [Header("Flama")]
    public Transform flama;

    [Header("Luz Cercana")]
    public Light2D luzCercana;

    [Header("Luces Medias")]
    public Light2D[] lucesMedias;

    [Header("Halos")]
    public Light2D[] halos;

    [Header("Duración")]
    public float tiempoApagado = 0.45f;

    [Header("Soplido")]
    public float inclinacionMax = 18f;
    public float estiramientoX = 1.25f;
    public float compresionY = 0.15f;

    [HideInInspector]
    public bool apagada = false;

    private bool apagandose = false;

    public void ApagarVela()
    {
        if (apagandose)
            return;

        StartCoroutine(ApagarRutina());
    }

    IEnumerator ApagarRutina()
    {
        apagandose = true;

        Vector3 escalaInicial = flama.localScale;

        float intensidadCercana =
            luzCercana != null ? luzCercana.intensity : 0f;

        float[] intensidadMedias = new float[lucesMedias.Length];
        float[] intensidadHalos = new float[halos.Length];

        for (int i = 0; i < lucesMedias.Length; i++)
        {
            if (lucesMedias[i] != null)
                intensidadMedias[i] = lucesMedias[i].intensity;
        }

        for (int i = 0; i < halos.Length; i++)
        {
            if (halos[i] != null)
                intensidadHalos[i] = halos[i].intensity;
        }

        float tiempo = 0f;

        while (tiempo < tiempoApagado)
        {
            tiempo += Time.deltaTime;

            float t = tiempo / tiempoApagado;

            // Encoger llama
            if (flama != null)
            {
                float rotacion =
                    Mathf.Sin(t * Mathf.PI * 0.8f) *
                    inclinacionMax;

                flama.localRotation =
                    Quaternion.Euler(
                        0,
                        0,
                        rotacion);

                Vector3 escalaFinal =
                    new Vector3(
                        0.35f,
                        0.02f,
                        1f);

                flama.localScale =
                    Vector3.Lerp(
                        escalaInicial,
                        escalaFinal,
                        t);
            }

            // Luz cercana
            if (luzCercana != null)
            {
                luzCercana.intensity =
                    Mathf.Lerp(intensidadCercana, 0f, t);
            }

            // Luces medias
            for (int i = 0; i < lucesMedias.Length; i++)
            {
                if (lucesMedias[i] != null)
                {
                    lucesMedias[i].intensity =
                        Mathf.Lerp(
                            intensidadMedias[i],
                            0f,
                            t);
                }
            }

            // Halos
            for (int i = 0; i < halos.Length; i++)
            {
                if (halos[i] != null)
                {
                    halos[i].intensity =
                        Mathf.Lerp(
                            intensidadHalos[i],
                            0f,
                            t);
                }
            }

            yield return null;
        }

        if (flama != null)
        {
            flama.localScale = Vector3.zero;
            flama.gameObject.SetActive(false);
        }

        if (luzCercana != null)
            luzCercana.enabled = false;

        foreach (Light2D luz in lucesMedias)
        {
            if (luz != null)
                luz.enabled = false;
        }

        foreach (Light2D halo in halos)
        {
            if (halo != null)
                halo.enabled = false;
        }

        apagada = true;
    }
}