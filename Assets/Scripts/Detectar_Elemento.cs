using UnityEngine;

public class Detectar_Elemento : MonoBehaviour
{
    public OBJETOS objeto; 
    
    [Tooltip("ID único para este objeto, ej: botella_nivel1")]
    public string idUnico; 

    void Start()
    {
        // Le preguntamos al Singleton si este objeto ya está en su registro
        if (InventoryManager.Instance != null && !string.IsNullOrEmpty(idUnico))
        {
            if (InventoryManager.Instance.YaFueRecogido(idUnico))
            {
                // Si el Singleton dice que ya lo tenemos, nos destruimos
                Destroy(gameObject);
            }
        }
    }

    void OnMouseUp()
    {
        if (objeto != null)
        {
            // 0. Para que aparesca panel de lectura para el jugador
            if (objeto.esLeible)
            {
                if (objeto.esLeible && PanelLectura.Instance != null)
                {
                    PanelLectura.Instance.MostrarTexto(objeto.texto);
                }
            }

            // 1. Agregamos el objeto visualmente al inventario
            InventoryManager.Instance.AgregarItem(objeto); 
            
            // 2. Le avisamos al Singleton que guarde este ID para el futuro
            if (!string.IsNullOrEmpty(idUnico))
            {
                InventoryManager.Instance.RegistrarObjetoRecogido(idUnico);
            }
            else
            {
                Debug.LogWarning("Olvidaste ponerle un idUnico a este objeto.");
            }
            
            // 3. Destruimos el objeto en la escena
            Destroy(gameObject); 
        }
    }
}