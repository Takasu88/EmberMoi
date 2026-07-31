using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class FinalSC : MonoBehaviour
{
    [Header("Parámetros")]
    public float tiempoFade;

    [Header("Referencias locales")]
    [SerializeField] private CanvasGroup texto1;
    [SerializeField] private CanvasGroup texto2;
    [SerializeField] private Button botonSalir;

    public void Salir ()
    {
        Debug.Log("Saliendo...");
        Application.Quit();
    }
    private void Start()
    {
        StartCoroutine(Cinematica());
    }

    private IEnumerator Cinematica()
    {
        yield return new WaitForSeconds(2f);
        StartCoroutine(Fade(texto1,1,tiempoFade));
        yield return new WaitForSeconds(3f);
        StartCoroutine(Fade(texto1, 0, tiempoFade));
        yield return new WaitForSeconds(2f);
        botonSalir.gameObject.SetActive(true);
        StartCoroutine(Fade(texto2, 1, tiempoFade));
    }

    public IEnumerator Fade(CanvasGroup canvasGroup, float targetAlpha, float duration)
    {
        float startAlpha = canvasGroup.alpha;
        float time = 0f;

        while (time < duration)
        {
            time += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, time / duration);
            yield return null;
        }

        canvasGroup.alpha = targetAlpha;
    }
}
