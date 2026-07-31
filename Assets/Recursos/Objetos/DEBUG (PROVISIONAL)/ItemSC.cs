using UnityEngine;
using UnityEngine.UI;

public class ItemSC : MonoBehaviour
{
    [Tooltip("Tipo de objeto")]
    public OBJETOS objeto;

    [Header("Dependencias")]
    [SerializeField] private Button boton;
    [SerializeField] private Image icono;

    public void Inicializar(OBJETOS obj)
    {
        objeto = obj;
        icono.sprite = objeto.sprite1;

        boton.onClick.RemoveAllListeners();
        boton.onClick.AddListener(AlHacerClick);
    }

    private void AlHacerClick()
    {
        Debug.Log("Objeto clickeado: " + objeto.nombreObjeto);
        Debug.Log("Texto: " + objeto.texto);

        if (objeto.abrePanel)
        {
            PanelLectura.Instance.MostrarTexto(objeto.texto);
        }

        // ESTA PARTE SE ENCARGA DE MEZCLAR Y DESTRUIR
        if (objeto.mezclable)
        {
            // Ahora sí compara el objeto anterior (ObjetoSeleccionado) con el objeto requerido para mezclar (objeto2)
            if (InventoryManager.Instance.ObjetoSeleccionado == objeto.objeto2)
            {
                InventoryManager.Instance.MezclarItems(InventoryManager.Instance.ObjetoSeleccionado, objeto);
                // Ponemos ObjetoSeleccionado en null para limpiar la selección después de mezclar
                InventoryManager.Instance.ObjetoSeleccionado = null;
                return;
            }
        }
        else if (objeto.destructible)
        {
            if (InventoryManager.Instance.ObjetoSeleccionado == objeto.destructor)
            {
                InventoryManager.Instance.DestruirItems(objeto);
                InventoryManager.Instance.ObjetoSeleccionado = null;
                return;
            }
        }
        else if (objeto.abrePanel)
        {
            InventoryManager.Instance.ActivarPanel();
        }
        InventoryManager.Instance.ObjetoSeleccionado = objeto;
    }
}