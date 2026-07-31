using UnityEngine;
using System.Collections;

public class ControladorSusto : MonoBehaviour
{
    [Header("Referencias Principales")]
    public ZoomEspejo scriptEspejo;
    public ZoomDucha scriptDucha; 
    public GameObject objetoDesactivar; // El cristal vacío
    public GameObject objetoActivar;    // El cristal con la huella

    [Header("Configuración del Tiempo")]
    public float tiempoDeEspera = 3f;

    [Header("Efecto Jump Scare (Temblor)")]
    public float duracionTemblor = 0.15f; 
    public float magnitudTemblor = 0.2f;  
    public AudioSource sonidoImpacto;     

    private bool eventoActivado = false; 
    private Camera camara; 

    // NUEVO: Variable estática que recordará si el susto ya pasó durante todo el juego
    private static bool sustoCompletado = false;

    void Start()
    {
        camara = MainCamera.Instance.Camera;

        // NUEVO: Al entrar a la escena, verificamos si el susto ya ocurrió antes
        if (sustoCompletado)
        {
            // Si ya ocurrió, ponemos el espejo directamente en su estado final (con la huella)
            if (objetoDesactivar != null) objetoDesactivar.SetActive(false);
            if (objetoActivar != null) objetoActivar.SetActive(true);
        }
    }

    void Update()
    {
        // Si el objeto de la huella ya está activo, reiniciamos el evento y salimos.
        if (objetoActivar != null && objetoActivar.activeSelf)
        {
            eventoActivado = false; 
            return;
        }

        // El susto inicia SI: el espejo está abierto Y el agua está abierta Y el evento no se ha activado aún
        if (scriptEspejo != null && scriptEspejo.EstaAbierto() && MoverManivela.AguaAbierta && !eventoActivado)
        {
            StartCoroutine(EjecutarSusto());
        }
        // Reiniciamos si el espejo se cierra o cierran el agua ANTES de los 3 segundos
        else if (scriptEspejo != null && (!scriptEspejo.EstaAbierto() || !MoverManivela.AguaAbierta) && eventoActivado)
        {
            ReiniciarEstado();
        }
    }

    IEnumerator EjecutarSusto()
    {
        eventoActivado = true;

        // 1. Tensión silenciosa (Mantenemos la imagen vacía)
        yield return new WaitForSeconds(tiempoDeEspera);

        // Verificamos si el jugador sigue viendo el espejo Y si el agua sigue abierta después de los 3 segundos
        if (scriptEspejo.EstaAbierto() && MoverManivela.AguaAbierta)
        {
            // 2. Corte Seco 
            if (objetoDesactivar != null) objetoDesactivar.SetActive(false);
            if (objetoActivar != null) objetoActivar.SetActive(true); 
            
            // NUEVO: Marcamos el evento como completado en la memoria global
            sustoCompletado = true;
            
            // 3. Sonido del golpe seco 
            if (sonidoImpacto != null) sonidoImpacto.Play();

            // 4. Efecto de Camera Shake 
            StartCoroutine(TemblorCamara());
        }
        else 
        {
            // Si el jugador cerró el espejo o el agua, cancelamos el evento
            eventoActivado = false;
        }
    }

    IEnumerator TemblorCamara()
    {
        if (camara == null) yield break;

        Vector3 posicionOriginal = camara.transform.position;
        float tiempoTranscurrido = 0f;

        while (tiempoTranscurrido < duracionTemblor)
        {
            float x = Random.Range(-1f, 1f) * magnitudTemblor;
            float y = Random.Range(-1f, 1f) * magnitudTemblor;

            camara.transform.position = new Vector3(posicionOriginal.x + x, posicionOriginal.y + y, posicionOriginal.z);

            tiempoTranscurrido += Time.deltaTime;
            yield return null; 
        }

        camara.transform.position = posicionOriginal;
    }

    private void ReiniciarEstado()
    {
        eventoActivado = false;
    }
}