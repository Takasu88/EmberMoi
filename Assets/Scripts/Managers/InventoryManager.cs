using Unity.VisualScripting;
using System.Collections.Generic;
using UnityEngine;

//SCRIPT ENCARGADO DE ALMACENAR LOS OBJETOS
public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance { get; private set; }
    // Añade esto en las variables de tu InventoryManager
    [Header("Paneles UI")]
     public GameObject panelEspecial;

// Añade este método en cualquier parte de tu InventoryManager
     public void ActivarPanel()
{
    if (panelEspecial != null)
    {
        panelEspecial.SetActive(true);
    }
}

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    } //SINGLETON DEL INVENTARIO, acceder con  InventoryManager.Instance
    
    [SerializeField] PanelInventario UIinventario; 

    public List<OBJETOS> Inventario = new List<OBJETOS>();

    [Tooltip("Acceder con InventoryManager.Instance.ObjetoSeleccionado")]
    public OBJETOS ObjetoSeleccionado;

    // --- NUEVO SISTEMA DE MEMORIA ---
    
    // Lista para guardar los IDs de los objetos que ya recogiste en el mundo
    public List<string> objetosRecogidosEnMundo = new List<string>();

    // Método para preguntar si un objeto ya se recogió en la escena
    public bool YaFueRecogido(string idObjeto)
    {
        return objetosRecogidosEnMundo.Contains(idObjeto);
    }

    // Método para registrar que un objeto se acaba de recoger
    public void RegistrarObjetoRecogido(string idObjeto)
    {
        if (!objetosRecogidosEnMundo.Contains(idObjeto))
        {
            objetosRecogidosEnMundo.Add(idObjeto);
        }
    }
    // --------------------------------

    public void AgregarItem(OBJETOS objeto)
    {
        Inventario.Add(objeto);
        UIinventario.ActualizarInventario();
    }
    
    public void EliminarItem(OBJETOS objeto) //SI ESTO DEVUELVE FALSE ES PORQUE NO ESTÁ EN EL INVENTARIO (MUY ÚTIL DE HECHO)
    {
        Inventario.Remove(objeto);
        UIinventario.ActualizarInventario();
    }
    
    public void MezclarItems(OBJETOS obj1, OBJETOS obj2)
    {
        Inventario.Add(obj1.resultado); //Crear nuevo objeto, eliminar los 2 objetos base
        Inventario.Remove(obj1);
        Inventario.Remove(obj2);
        ObjetoSeleccionado = null; //Quitar el objeto seleccionado para prevenir errores
        UIinventario.ActualizarInventario();
    }
    
    public void DestruirItems(OBJETOS obj)
    {
        Inventario.Remove(obj);
        Inventario.Add(obj.objetoDestruido);
        ObjetoSeleccionado = null;
        UIinventario.ActualizarInventario();
    }
}
