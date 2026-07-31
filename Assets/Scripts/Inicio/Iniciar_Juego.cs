using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Botones : MonoBehaviour
{
    [Tooltip("Primera escena que se va a cargar")]
    public NIVEL escena;

    [SerializeField] private CanvasGroup canvasGroup;

    [Header("Vela")]
    [SerializeField] private VelaApagado vela;

    [Header("Sonido Inicio")]
    [SerializeField] private AudioSource audioEventos;
    [SerializeField] private AudioClip sonidoSoplido;

    // Ya no usamos SerializeField porque lo asignaremos automáticamente
    private GameObject experienciaDeJuego;

    void Start()
    {
        // 1. Buscamos el objeto padre "Musica" en las escenas cargadas
        GameObject musicaPadre = GameObject.Find("Musica");
        
        if (musicaPadre != null)
        {
            // 2. Buscamos al hijo "Experiencia de juego" (incluso si está desactivado)
            Transform experienciaTransform = musicaPadre.transform.Find("Experiencia de juego");
            
            if (experienciaTransform != null)
            {
                experienciaDeJuego = experienciaTransform.gameObject;
            }
            else
            {
                Debug.LogWarning("Se encontró 'Musica', pero no se encontró su hijo 'Experiencia de juego'.");
            }
        }
        else
        {
            Debug.LogWarning("No se encontró el objeto 'Musica' en la escena.");
        }
    }

    public void IniciarJuego()
    {
        // Activamos el objeto si lo encontramos
        if (experienciaDeJuego != null)
        {
            experienciaDeJuego.SetActive(true);
        }

        StartCoroutine(IniciarJuegoConSoplido());
    }

    IEnumerator IniciarJuegoConSoplido()
    {
        if (audioEventos != null && sonidoSoplido != null)
            audioEventos.PlayOneShot(sonidoSoplido);

        if (vela != null)
            vela.ApagarVela();

        yield return new WaitUntil(() => vela == null || vela.apagada);

        yield return new WaitForSeconds(0.25f);

        Cambiar_Escena.Instance.ActualizarNivel(escena);
    }

    public void OcultarUI()
    {
        StartCoroutine(FadeCanvas(1f, 0f, 0.5f));
    }

    public void CerrarJuego()
    {
        Debug.Log("Cerrando el juego..."); 
        Application.Quit(); 
    }

    IEnumerator FadeCanvas(float inicio, float fin, float duracion)
    {
        float t = 0;

        while (t < duracion)
        {
            t += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(inicio, fin, t / duracion);
            yield return null;
        }

        canvasGroup.alpha = fin;
    }
}