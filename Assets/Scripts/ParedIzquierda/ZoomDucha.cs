using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class ZoomDucha : MonoBehaviour

{

    public Camera camara;

    public FadeManager fadeManager;

    public Collider2D colliderManivelaDerecha;

    public Collider2D colliderManivelaIzquierda;
    public GameObject botonIzquierdo;
    public GameObject botonDerecho;

    private bool abierto = false;

    public bool EstaAbierto()
    {
        return abierto;
    }





    private void Start()

    {

        camara = MainCamera.Instance.Camera; //Esto accede al singleton de la camara (MainCamera.Instance)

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

                Vector2 mousePos =

                    camara.ScreenToWorldPoint(Mouse.current.position.ReadValue());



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


        camara.orthographicSize = 1f;

        colliderManivelaDerecha.enabled = true;

        colliderManivelaIzquierda.enabled = true;



        yield return StartCoroutine(fadeManager.FadeIn());

    }



    IEnumerator CerrarPuzzle()

    {


        yield return StartCoroutine(fadeManager.FadeOut());
        botonIzquierdo.SetActive(true);
        botonDerecho.SetActive( true);


        colliderManivelaDerecha.enabled = false;

        colliderManivelaIzquierda.enabled = false;



        camara.orthographicSize = 5f;



        yield return StartCoroutine(fadeManager.FadeIn());



        abierto = false;

    }

}