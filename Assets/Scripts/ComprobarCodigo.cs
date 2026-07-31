using UnityEngine;
using System.Collections;

public class ComprobarCodigo : MonoBehaviour
{
    public NumeroCandado numero1;
    public NumeroCandado numero2;
    public NumeroCandado numero3;
    public NumeroCandado numero4;

    public ZoomPuerta zoomPuerta;

    public AudioSource audioSource;

    public AudioClip sonidoConfirmar;
    public AudioClip sonidoError;

    public void Confirmar()
    {
        StartCoroutine(ConfirmarRutina());
    }

    IEnumerator ConfirmarRutina()
    {
        audioSource.PlayOneShot(sonidoConfirmar);

        yield return new WaitForSeconds(0.12f);

        bool correcto =
            numero1.ObtenerValor() == 1 &&
            numero2.ObtenerValor() == 9 &&
            numero3.ObtenerValor() == 5 &&
            numero4.ObtenerValor() == 8;

        if (correcto)
        {
            zoomPuerta.CodigoCorrecto();
        }
        else
        {
            audioSource.PlayOneShot(sonidoError);
        }
    }
}