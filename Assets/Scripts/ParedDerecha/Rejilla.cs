using UnityEngine;
using System.Collections.Generic; // NUEVO: Necesario para usar Listas

public class Rejilla : MonoBehaviour
{
    [Tooltip("Cual es el objeto que debes tener seleccionado para poder proseguir")]
    [SerializeField] private OBJETOS objetoNecesario;
    
    [Tooltip("El nuevo sprite que se mostrará cuando se abra la rejilla")]
    [SerializeField] private Sprite spriteAbierto; 

    [Tooltip("Escribe un ID ÚNICO para esta rejilla en el Inspector (ej: 'rejilla_baño')")]
    public string idUnico; // NUEVO: Identificador para esta rejilla específica

    private SpriteRenderer _spriteRenderer; 

    // NUEVO: Memoria global que recordará qué rejillas ya abriste durante la partida
    private static List<string> rejillasAbiertas = new List<string>();

    private void Start()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();

        // NUEVO: Al entrar a la escena, verificamos si esta rejilla ya fue abierta antes
        if (rejillasAbiertas.Contains(idUnico))
        {
            // Si ya está en la memoria, le ponemos el sprite abierto de inmediato
            if (_spriteRenderer != null && spriteAbierto != null)
            {
                _spriteRenderer.sprite = spriteAbierto;
            }
        }
    }

    private void OnMouseUp()
    {
        // NUEVO: Si la rejilla ya está abierta, ignoramos el clic para no ejecutar el código de nuevo
        if (rejillasAbiertas.Contains(idUnico)) return;

        // Hay que comprobar que objeto esta seleccionado
        if (InventoryManager.Instance.ObjetoSeleccionado == objetoNecesario)
        {
            AbrirRejilla();
        }
    }
    
    private void AbrirRejilla()
    {
        if (_spriteRenderer != null && spriteAbierto != null)
        {
            _spriteRenderer.sprite = spriteAbierto;

            // NUEVO: Guardamos en la memoria estática que esta rejilla acaba de ser abierta
            if (!string.IsNullOrEmpty(idUnico))
            {
                rejillasAbiertas.Add(idUnico);
            }
            else
            {
                Debug.LogWarning("¡Olvidaste ponerle un idUnico a la rejilla en el Inspector!");
            }
        }
        else
        {
            Debug.LogWarning("Falta asignar el SpriteRenderer o el Sprite Abierto en el inspector.");
        }
    }
}