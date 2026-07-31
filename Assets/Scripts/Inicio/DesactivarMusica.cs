using UnityEngine;

public class ControlMusica : MonoBehaviour
{
    [Header("Configuración de Música")]
    [Tooltip("Arrastra aquí el GameObject de la música que quieres desactivar (ej. 'Experiencia de juego')")]
    [SerializeField] private GameObject musicaFondo;

    // Este es el método que llamarás desde tu botón o evento
    public void DesactivarMusica()
    {
        if (musicaFondo != null)
        {
            // Apaga el GameObject por completo
            musicaFondo.SetActive(false); 
            Debug.Log("La música ha sido desactivada.");
        }
        else
        {
            Debug.LogWarning("¡Falta asignar el objeto! Arrastra la música al espacio en el Inspector.");
        }
    }
}