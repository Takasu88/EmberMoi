using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using System.Collections;

public class ZoomPuerta : MonoBehaviour
{
    public Camera camara;
    public FadeManager fadeManager;
    public GameObject canvasCodigo;
    public GameObject puerta;
    public GameObject candado;
    public GameObject botonIzquierdo;
    public GameObject botonDerecho;
    public GameObject pasillo;
    public AudioSource audioSource;
    public AudioClip sonidoError;
    public AudioClip sonidoAbrir;
    private bool abierto = false;

    // Ya no buscamos estrictamente en el Start para evitar el error de carga inicial
    private void Start()
    {
        ObtenerReferenciasFaltantes();
    }

    // Este método busca los objetos solo si están vacíos
    private void ObtenerReferenciasFaltantes()
    {
        if (camara == null)
        {
            if (MainCamera.Instance != null) camara = MainCamera.Instance.Camera;
            else camara = Camera.main; // Respaldo de seguridad
        }

        if (botonIzquierdo == null) botonIzquierdo = GameObject.Find("UI/BotonesMovimiento/Izquierda");
        if (botonDerecho == null) botonDerecho = GameObject.Find("UI/BotonesMovimiento/Derecha");
    }

    void Update()
    {
        if (!abierto)
        {
            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
                {
                    return; 
                }

                // Asegurarnos de tener la cámara antes de usar ScreenToWorldPoint
                ObtenerReferenciasFaltantes();
                if (camara == null) return; 

                Vector2 mousePos = camara.ScreenToWorldPoint(Mouse.current.position.ReadValue());
                Collider2D hit = Physics2D.OverlapPoint(mousePos);

                if (hit != null && hit.gameObject == gameObject)
                {
                    StartCoroutine(AbrirPuzzle());
                }
            }
        }

        if (abierto && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            StartCoroutine(CerrarPuzzle());
        }
    }

    IEnumerator AbrirPuzzle()
    {
        abierto = true;
        
        // Buscamos las referencias justo antes de usarlas por si acaso falló el Start
        ObtenerReferenciasFaltantes();

        yield return StartCoroutine(fadeManager.FadeOut());
        
        // Verificación de seguridad para no crashear
        if (botonIzquierdo != null) botonIzquierdo.SetActive(false);
        if (botonDerecho != null) botonDerecho.SetActive(false);

        if (camara != null) camara.orthographicSize = 1f;
        canvasCodigo.SetActive(true);
        
        yield return StartCoroutine(fadeManager.FadeIn());
    }

    IEnumerator CerrarPuzzle()
    {
        ObtenerReferenciasFaltantes();

        yield return StartCoroutine(fadeManager.FadeOut());
        
        if (botonIzquierdo != null) botonIzquierdo.SetActive(true);
        if (botonDerecho != null) botonDerecho.SetActive(true);

        canvasCodigo.SetActive(false);
        if (camara != null) camara.orthographicSize = 5f;
        
        yield return StartCoroutine(fadeManager.FadeIn());
        abierto = false;
    }

    public void CodigoCorrecto()
    {
        audioSource.PlayOneShot(sonidoAbrir);
        StartCoroutine(AbrirPuerta());
    }

    IEnumerator AbrirPuerta()
    {
        ObtenerReferenciasFaltantes();

        if (audioSource != null && sonidoAbrir != null)
            audioSource.PlayOneShot(sonidoAbrir);


        yield return StartCoroutine(fadeManager.FadeOut());
        
        SpriteRenderer sr = puerta.GetComponent<SpriteRenderer>();
        if (sr != null) sr.enabled = false;

        BoxCollider2D col = puerta.GetComponent<BoxCollider2D>();
        if (col != null) col.enabled = false;

        canvasCodigo.SetActive(false);
        if (camara != null) camara.orthographicSize = 5f;

        yield return new WaitForSeconds(0.3f);
        yield return StartCoroutine(fadeManager.FadeIn());

        abierto = false;
        pasillo.SetActive(true);
    }
}