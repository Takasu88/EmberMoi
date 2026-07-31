using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


public class Cambiar_Escena : MonoBehaviour
{
    [Header("Configuración de Niveles")]
    [Tooltip("Primera escena que se va a cargar")]
    public NIVEL nivelActual;

    [Header("Dependencias")]
    [SerializeField] private GameObject UI;

    [Header("Debug, solo lectura")]
    [SerializeField] private int _indiceEscena;
    [SerializeField] private string escenaCargada;

    [SerializeField] private int indiceNivelActual;

    private Animator animator;
    private bool estaCambiando = false;
    private bool pantallaNegra = false;

    public static Cambiar_Escena Instance { get; private set; }//Esto es el singleton
    private void Awake()
    {
        // Si ya existe un Cambiar_Escena, destruye este.
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        // Este pasa a ser la única instancia.
        Instance = this;

        // Si el objeto debe sobrevivir al cambio de escenas:
        DontDestroyOnLoad(gameObject);
    } //Esto es el singleton de Cambiar_Escena, para acceder a ella usar -> Cambiar_Escena.Instance

    void Start()
    {
        QualitySettings.vSyncCount = 0; // Desactiva VSync para que funcione el límite
        Application.targetFrameRate = 60; //Poner limite de fps
        animator = GetComponentInChildren<Animator>();
        if (string.IsNullOrEmpty(escenaCargada))
        {
            Debug.Log("Inicializando escenas");
            StartCoroutine(InicializarEscena());
        }
    }
    public void BlackScreen() //Evento activado al terminar la animación del fade
    {
        pantallaNegra = true;
    }

    // Botón derecha
    public void AvanzarEscena()
    {
        if (estaCambiando || nivelActual.Escenas.Length == 0) return;

        int siguienteIndice = indiceNivelActual + 1;

        if (siguienteIndice >= nivelActual.Escenas.Length)
        {
            siguienteIndice = 0;
        }

        StartCoroutine(CambiarEscena(siguienteIndice));
    }

    // Botón izquierda
    public void RetrocederEscena()
    {
        if (estaCambiando || nivelActual.Escenas.Length == 0) return;

        int anteriorIndice = indiceNivelActual - 1;

        if (anteriorIndice < 0)
        {
            anteriorIndice = nivelActual.Escenas.Length - 1;
        }

        StartCoroutine(CambiarEscena(anteriorIndice));
    }
    public void ActualizarNivel(NIVEL nuevoNivel)
    {
        if (estaCambiando)
            return;

        nivelActual = nuevoNivel;
        indiceNivelActual = 0;
        StartCoroutine(CambiarEscena(0));
    }//PARA CAMBIAR DE NIVEL, Hay que darle otro ScriptableObject (NIVEL)

    private IEnumerator CambiarEscena(int indice)
    {
        Debug.Log("Cambiando escena a: " + indice);
        string nuevaEscena = nivelActual.Escenas[indice];
        estaCambiando = true;

        animator.SetTrigger("Transicion");

        yield return new WaitUntil(() => pantallaNegra == true);
        AsyncOperation carga =
            SceneManager.LoadSceneAsync(
                nuevaEscena,
                LoadSceneMode.Additive);

        yield return carga;

        Scene nueva =
            SceneManager.GetSceneByName(nuevaEscena);

        SceneManager.SetActiveScene(nueva);

        animator.SetTrigger("Transicion");
        pantallaNegra = false;

        if (!string.IsNullOrEmpty(escenaCargada))
        {
            yield return SceneManager.UnloadSceneAsync(escenaCargada);
        }

        escenaCargada = nuevaEscena;

        indiceNivelActual = indice;
        estaCambiando = false;
        ControlarUI(nivelActual);
    }
    private IEnumerator InicializarEscena()
    {
        string nuevaEscena = nivelActual.Escenas[0];
        AsyncOperation carga =
            SceneManager.LoadSceneAsync(
                nuevaEscena,
                LoadSceneMode.Additive);

        yield return carga;

        Scene nueva =
            SceneManager.GetSceneByName(nuevaEscena);

        SceneManager.SetActiveScene(nueva);
        escenaCargada = nuevaEscena;
        indiceNivelActual = 0;

        yield return null;
        animator.enabled = true;

        ControlarUI(nivelActual);
    } //PARA INICIAR POR PRIMERA VEZ EL NIVEL
    private void ControlarUI(NIVEL nivel)
    {
        if(nivel.Gameplay)
            UI.SetActive (true);
        else
            UI.SetActive(false);
    }
}