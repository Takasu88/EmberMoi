using UnityEngine;
using UnityEngine.EventSystems;

public class Objeto_Inventario : MonoBehaviour, IPointerClickHandler
{
    [Header("Configuración del Ítem")]
    [SerializeField] private OBJETOS datosObjeto; 

    private SpriteRenderer spriteRenderer;

    // Eliminamos la variable local de InventoryManager

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (datosObjeto != null && spriteRenderer != null)
        {
            spriteRenderer.sprite = datosObjeto.sprite1;
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        Debug.Log("¡EL CLICK SÍ LLEGÓ USANDO ONPOINTERCLICK!");

        // Ahora solo verificamos que los datos del objeto existan
        if (datosObjeto != null)
        {
            // Llamamos directamente a la Instancia del Singleton
            InventoryManager.Instance.AgregarItem(datosObjeto);
            Destroy(gameObject);
        }
    }
}
