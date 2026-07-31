using UnityEngine;
using System.Collections;

public class MoverManivela : MonoBehaviour
{
    [Header("Configuración del Agua")]
    public ParticleSystem particulasAgua; 
    public float gradosPorGiro = 90f;
    public int numeroDeGirosParaActivar = 1; // 1 giro completo

    [Header("Configuración de la Niebla")]
    public GameObject niebla;
    public GameObject AuidioAgua; 
    
    [Range(0f, 255f)]
    [Tooltip("Controla qué tan gruesa será la niebla (0 = invisible, 255 = sólida)")]
    public float opacidadMaximaNiebla = 5f; 
    
    public float duracionAnimacionNiebla = 16f; 

    private Coroutine rutinaNiebla;
    private bool aguaAbierta = false; 

    private float lastMouseAngle;
    private Camera mainCamera;
    
    private float rotacionAcumulada = 0f; 

    // --- VARIABLES ESTÁTICAS PARA MANTENER EL ESTADO ENTRE ESCENAS ---
    private static bool estadoGuardado = false;
    private static float rotacionAcumuladaGuardada = 0f;
    private static bool aguaEstabaAbierta = false;
    // -----------------------------------------------------------------
    public static bool AguaAbierta
    {
        get { return aguaEstabaAbierta; }
    }

    void Start()
    {
        mainCamera = MainCamera.Instance.Camera;

        // Restauramos el estado acumulado si ya fue guardado previamente
        if (estadoGuardado)
        {
            rotacionAcumulada = rotacionAcumuladaGuardada;
        }
        else
        {
            rotacionAcumulada = 0f;
        }

        // Aplicamos la rotación acumulada a la manivela
        transform.rotation = Quaternion.Euler(0, 0, rotacionAcumulada);

        if (particulasAgua != null)
        {
            particulasAgua.Stop();
        }

        // 1. Buscamos el Audio
        GameObject objetoMusica = GameObject.Find("Musica");
        if (objetoMusica != null)
        {
            if (AuidioAgua == null)
            {
                Transform transformAudio = objetoMusica.transform.Find("DuchaAudio");
                if (transformAudio != null)
                {
                    AuidioAgua = transformAudio.gameObject;
                }
                else
                {
                    Debug.LogWarning("No se encontró 'DuchaAudio' dentro de 'Musica'.");
                }
            }
        }
        else
        {
            Debug.LogWarning("No se encontró el objeto padre 'Musica' en la escena.");
        }

        // 2. Buscamos la Niebla
        GameObject objetoUI = GameObject.Find("UI");
        if (objetoUI != null)
        {
            if (niebla == null)
            {
                Transform transformNiebla = objetoUI.transform.Find("Niebla");
                if (transformNiebla != null)
                {
                    niebla = transformNiebla.gameObject;
                }
            }
        }
        
        // --- RESTAURACIÓN DEL ESTADO AL CARGAR LA ESCENA ---
        if (estadoGuardado && aguaEstabaAbierta)
        {
            aguaAbierta = true;
            
            if (particulasAgua != null) particulasAgua.Play();
            if (AuidioAgua != null) AuidioAgua.SetActive(true);
            
            if (niebla != null)
            {
                niebla.SetActive(true);
                MeshRenderer rendererNiebla = niebla.GetComponent<MeshRenderer>();
                if (rendererNiebla != null)
                {
                    // Forzamos la opacidad máxima directamente sin la animación
                    Material materialNiebla = rendererNiebla.material;
                    Color color = materialNiebla.GetColor("_BaseColor"); 
                    color.a = opacidadMaximaNiebla / 255f; 
                    materialNiebla.SetColor("_BaseColor", color);
                }
            }
        }
        else
        {
            // Apagar si no estaba activado
            if (AuidioAgua != null) AuidioAgua.SetActive(false);
            if (niebla != null) niebla.SetActive(false);
        }
    }

    void OnMouseDown()
    {
        Vector3 mouseWorldPos = mainCamera.ScreenToWorldPoint(Input.mousePosition);
        Vector2 direction = mouseWorldPos - transform.position;
        
        lastMouseAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
    }

    void OnMouseDrag()
    {
        Vector3 mouseWorldPos = mainCamera.ScreenToWorldPoint(Input.mousePosition);
        Vector2 direction = mouseWorldPos - transform.position;
        
        float currentMouseAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        float frameDelta = Mathf.DeltaAngle(lastMouseAngle, currentMouseAngle);
        lastMouseAngle = currentMouseAngle;

        // Acumulamos los grados totales girados (permite múltiples vueltas limpias)
        rotacionAcumulada += frameDelta;
        transform.Rotate(Vector3.forward, frameDelta);
        
        // Guardamos los datos de rotación y estado
        rotacionAcumuladaGuardada = rotacionAcumulada;
        estadoGuardado = true;

        float gradosObjetivo = gradosPorGiro * numeroDeGirosParaActivar; // 360 * 5 = 1800 grados

        if (rotacionAcumulada >= gradosObjetivo)
        {
            if (!aguaAbierta) 
            {
                aguaAbierta = true;
                aguaEstabaAbierta = true; // Guardamos que se abrió
                
                if (particulasAgua != null) particulasAgua.Play();
                
                if (rutinaNiebla != null) StopCoroutine(rutinaNiebla);
                rutinaNiebla = StartCoroutine(EfectoNiebla(true));
            }
        }
        else
        {
            if (aguaAbierta) 
            {
                aguaAbierta = false;
                aguaEstabaAbierta = false; // Guardamos que se cerró
                
                if (particulasAgua != null) particulasAgua.Stop();
                
                if (AuidioAgua != null) AuidioAgua.SetActive(false);
                
                if (rutinaNiebla != null) StopCoroutine(rutinaNiebla);
                rutinaNiebla = StartCoroutine(EfectoNiebla(false));
            }
        }
    }

    IEnumerator EfectoNiebla(bool aparecer)
    {
        // El pequeño retraso para que caiga el agua primero
        if (aparecer)
        {
            yield return new WaitForSeconds(1.5f); 
            
            // Activamos el sonido del agua después del retraso
            if (AuidioAgua != null) AuidioAgua.SetActive(true);
        }

        if (niebla == null) yield break;

        niebla.SetActive(true);
        MeshRenderer rendererNiebla = niebla.GetComponent<MeshRenderer>();
        
        if (rendererNiebla == null) yield break;

        Material materialNiebla = rendererNiebla.material;
        Color color = materialNiebla.GetColor("_BaseColor"); 
        
        // Si la niebla recién va a aparecer (y no estaba a medias), forzamos que empiece en 0
        if (aparecer && color.a >= (opacidadMaximaNiebla / 255f)) 
        {
            color.a = 0f;
        }

        float alphaInicial = color.a; 
        float alphaObjetivo = aparecer ? (opacidadMaximaNiebla / 255f) : 0f; 
        
        float tiempoPasado = 0f;

        while (tiempoPasado < duracionAnimacionNiebla)
        {
            tiempoPasado += Time.deltaTime;
            
            color.a = Mathf.Lerp(alphaInicial, alphaObjetivo, tiempoPasado / duracionAnimacionNiebla);
            materialNiebla.SetColor("_BaseColor", color);
            
            yield return null; 
        }

        // Forzamos el valor final
        color.a = alphaObjetivo;
        materialNiebla.SetColor("_BaseColor", color);

        if (!aparecer)
        {
            niebla.SetActive(false);
        }
    }
}