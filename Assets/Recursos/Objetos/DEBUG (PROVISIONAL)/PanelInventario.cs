using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PanelInventario : MonoBehaviour
{
    [SerializeField] private InventoryManager InvManager;
    [SerializeField] private GameObject ItemPrefab;
    private List<OBJETOS> _inventario = new List<OBJETOS>();
    public void ActualizarInventario()
    {
        _inventario = InvManager.Inventario;
        
        for (int i = 0; i < transform.childCount; i++) //DESTRUIR TODO 
        {
            Destroy(transform.GetChild(i).gameObject);
        }
        foreach (var item in _inventario) { //REHACER TODO
            GameObject g = Instantiate(ItemPrefab, transform);
            g.GetComponent<ItemSC>().Inicializar(item);
        }
    }
}
