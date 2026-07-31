using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MenuPrincipal : MonoBehaviour
{
    [Header("Referencias")]
    public RectTransform selector;
    public TextMeshProUGUI[] textos;
    public Button[] botones;

    [Header("Colores")]
    public Color colorNormal = new Color32(191, 175, 147, 255);
    public Color colorSeleccion = new Color32(212, 162, 74, 255);

    [Header("Escala")]
    public float escalaNormal = 1f;
    public float escalaSeleccion = 1.05f;

    [Header("Selector")]
    public Vector2 offsetSelector = new Vector2(0, -28);
    public float velocidadSelector = 12f;

    // AUDIO UI
    [Header("Audio UI")]
    public AudioSource audioUI;
    public AudioClip sonidoMover;
    public AudioClip sonidoAceptar;

    // AUDIO AMBIENTE
    [Header("Audio Ambiente")]
    public AudioSource audioAmbiente;
    public AudioClip[] ambientes;

    [Header("Respiración del Menú")]
    public AudioClip respiracionPesada;
    public float tiempoMinRespiracion = 15f;
    public float tiempoMaxRespiracion = 30f;

    private int indiceActual = 0;
    private Vector3 posicionObjetivo;
    private float temporizadorRespiracion;

    void Start()
    {
        ActualizarMenu(true);
        posicionObjetivo = selector.position;

        temporizadorRespiracion = Random.Range(
            tiempoMinRespiracion,
            tiempoMaxRespiracion);
    }

    void Update()
    {
        ControlesTeclado();

        selector.position = Vector3.Lerp(
            selector.position,
            posicionObjetivo,
            velocidadSelector * Time.deltaTime);

        ControlarRespiracion();
    }

    void ControlesTeclado()
    {
        if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S))
        {
            indiceActual++;

            if (indiceActual >= textos.Length)
                indiceActual = 0;

            ActualizarMenu();
        }

        if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W))
        {
            indiceActual--;

            if (indiceActual < 0)
                indiceActual = textos.Length - 1;

            ActualizarMenu();
        }

        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
        {
            if (audioUI != null && sonidoAceptar != null)
                audioUI.PlayOneShot(sonidoAceptar);

            botones[indiceActual].onClick.Invoke();
        }
    }

    public void Seleccionar(int indice)
    {
        if (indice == indiceActual)
            return;

        indiceActual = indice;

        ActualizarMenu();
    }

    void ActualizarMenu(bool inicio = false)
    {
        for (int i = 0; i < textos.Length; i++)
        {
            if (i == indiceActual)
            {
                textos[i].color = colorSeleccion;
                textos[i].rectTransform.localScale =
                    Vector3.one * escalaSeleccion;
            }
            else
            {
                textos[i].color = colorNormal;
                textos[i].rectTransform.localScale =
                    Vector3.one * escalaNormal;
            }
        }

        posicionObjetivo =
            textos[indiceActual].transform.position +
            (Vector3)offsetSelector;

        if (!inicio && audioUI != null && sonidoMover != null)
            audioUI.PlayOneShot(sonidoMover);
    }

    void ControlarRespiracion()
    {
        if (audioAmbiente == null || respiracionPesada == null)
            return;

        temporizadorRespiracion -= Time.deltaTime;

        if (temporizadorRespiracion <= 0f)
        {
            audioAmbiente.PlayOneShot(respiracionPesada);

            temporizadorRespiracion = Random.Range(
                tiempoMinRespiracion,
                tiempoMaxRespiracion);
        }
    }

    // FUNCIONES PARA EL FUTURO

    public void CambiarAmbiente(int indice)
    {
        if (audioAmbiente == null)
            return;

        if (indice < 0 || indice >= ambientes.Length)
            return;

        audioAmbiente.clip = ambientes[indice];
        audioAmbiente.loop = true;
        audioAmbiente.Play();
    }

    public void DetenerAmbiente()
    {
        if (audioAmbiente != null)
            audioAmbiente.Stop();
    }
}