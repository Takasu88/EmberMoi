using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class MusicaPanel : MonoBehaviour
{
    [Header("Elementos de la Interfaz")]
    public GameObject panelDeAudio;
    public Slider sliderVolumen;
    
    [Header("Animación")]
    public Animator animator; // Asigna aquí el Animator del panel desde el Inspector

    void Start()
    {
        // Oculta el panel al iniciar el juego
        panelDeAudio.SetActive(false);

        // Carga el volumen guardado previamente (o 1 por defecto)
        float volumenGuardado = PlayerPrefs.GetFloat("VolumenJuego", 1f);
        AudioListener.volume = volumenGuardado; 
        
        // Sincroniza el slider con el volumen actual
        if(sliderVolumen != null)
        {
            sliderVolumen.value = volumenGuardado;
        }
    }

    // Esta función se conectará al Botón de Abrir
    public void AbrirMenu()
    {
        // 1. PRIMERO activamos el objeto para que el Animator pueda encenderse
        panelDeAudio.SetActive(true);
        
        // 2. LUEGO disparamos el trigger de la animación de entrada
        animator.SetTrigger("InAudio");
    }

    // Esta función se conectará al Botón de Cerrar
    public void CerrarMenu()
    {
        // 1. Disparamos la animación de salida mientras el objeto sigue activo
        animator.SetTrigger("OutAudio");
        
        // 2. Iniciamos la corrutina para darle tiempo a la animación de reproducirse
        StartCoroutine(OcultarPanelConRetraso());
    }

    // Corrutina que maneja el tiempo de la animación de salida
    private IEnumerator OcultarPanelConRetraso()
    {
        // Espera exactamente 0.35 segundos (el tiempo que dura tu animación)
        yield return new WaitForSeconds(0.35f);
        
        // Una vez terminada la animación, recién desactivamos el objeto
        panelDeAudio.SetActive(false);
    }

    // Esta función se conectará al Slider
    public void CambiarVolumen(float valor)
    {
        AudioListener.volume = valor; // Cambia el volumen global
        PlayerPrefs.SetFloat("VolumenJuego", valor); // Guarda el volumen para la próxima vez
    }

    //ESTO PARA QUE EL ZOOM NO SE QUEDE ACTIVADO AL SALIR
    public void DesactivarZoom()
    {
        StartCoroutine(CerrarZoom());
    }
    private IEnumerator CerrarZoom()
    {
        yield return new WaitForSeconds(0.9f); //Aqui puede descoordinarse, si deja de funcionar CHECAR AQUI <-
        Camera camara = MainCamera.Instance.Camera;
        camara.transform.position = new Vector3(0, 0, -10);
        camara.orthographicSize = 5f;
    }
}