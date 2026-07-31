using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class ZoomEspejo : MonoBehaviour
{
    public Camera camara;
    public FadeManager fadeManager;

    private bool abierto = false;
    private Vector3 posicionOriginalCamara; 

    // Variable para guardar el collider
    private Collider2D miCollider;
    public GameObject botonIzquierdo;
    public GameObject botonDerecho;

    private void Start()
    {
        camara = MainCamera.Instance.Camera; 
        
        // Obtenemos el collider que está en este mismo objeto
        miCollider = GetComponent<Collider2D>();
        botonIzquierdo = GameObject.Find("UI/BotonesMovimiento/Izquierda");
        botonDerecho = GameObject.Find("UI/BotonesMovimiento/Derecha");

        // Verificación de seguridad
        if (botonIzquierdo != null && botonDerecho != null)
        {
            Debug.Log("¡Botones Izquierda y Derecha encontrados correctamente!");
            
        }
        else
        {
            Debug.LogWarning("No se encontraron los botones. Asegúrate de que estén activos al iniciar el juego.");
        }
    }

    void Update()
    {
        if (!abierto)
        {
            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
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

        yield return StartCoroutine(fadeManager.FadeOut());
        botonIzquierdo.SetActive(false);
        botonDerecho.SetActive(false);

        posicionOriginalCamara = camara.transform.position;

        // NUEVO: Calculamos el centro visual basándonos en el Collider, no en el Transform
        Vector3 centroDelEspejo = miCollider.bounds.center;

        // Movemos la cámara al centro del collider
        camara.transform.position = new Vector3(centroDelEspejo.x, centroDelEspejo.y, posicionOriginalCamara.z);
        
        camara.orthographicSize = 1.4f;

        yield return StartCoroutine(fadeManager.FadeIn());
    }

    IEnumerator CerrarPuzzle()
    {
        yield return StartCoroutine(fadeManager.FadeOut());
        botonIzquierdo.SetActive(true);
        botonDerecho.SetActive(true);

        camara.orthographicSize = 5f;
        camara.transform.position = posicionOriginalCamara;

        yield return StartCoroutine(fadeManager.FadeIn());

        abierto = false;
    }

    // --- NUEVO MÉTODO AÑADIDO ---
    /// <summary>
    /// Devuelve true si el espejo está abierto (en modo puzzle), false en caso contrario.
    /// </summary>
    public bool EstaAbierto()
    {
        return abierto;
    }
}