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
        InventoryManager.Instance.ObjetoSeleccionado = objeto;

        Debug.Log("Objeto seleccionado: " + objeto.nombreObjeto);
        Debug.Log("Texto: " + objeto.texto);

        if (objeto.abrePanel)
        {
            PanelLectura.Instance.MostrarTexto(objeto.texto);
        }

        Debug.Log("Seleccionado: " + objeto.name);
        
        // ESTA PARTE SE ENCARGA DE MEZCLAR Y DESTRUIR
        if (objeto.mezclable)
        {
            if (InventoryManager.Instance.ObjetoSeleccionado == objeto.objeto2)
            {
                InventoryManager.Instance.MezclarItems(InventoryManager.Instance.ObjetoSeleccionado, objeto);
                return;
            }
        } 
        else if (objeto.destructible)
        {
            if (InventoryManager.Instance.ObjetoSeleccionado == objeto.destructor)
            {
                InventoryManager.Instance.DestruirItems(objeto);
                // Aquí podrías poner un return; si no quieres que el objeto destruido quede seleccionado
            }
        }
        // NUEVA PARTE: COMPROBAR SI ABRE PANEL
        else if (objeto.abrePanel) 
        {
            // Le decimos al Manager que active el panel. 
            // Esto requiere que crees el método ActivarPanel() en tu InventoryManager.
            InventoryManager.Instance.ActivarPanel();
        }

        InventoryManager.Instance.ObjetoSeleccionado = objeto;
    }
}