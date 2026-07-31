using UnityEngine;
using TMPro;

public class NumeroCandado : MonoBehaviour
{
    public TextMeshProUGUI texto;

    public AudioSource audioSource;
    public AudioClip sonidoGirar;

    int valor = 0;

    public void CambiarNumero()
    {
        valor++;

        if (valor > 9)
            valor = 0;

        texto.text = valor.ToString();

        if (audioSource != null && sonidoGirar != null)
            audioSource.PlayOneShot(sonidoGirar);
    }

    public int ObtenerValor()
    {
        return valor;
    }
}