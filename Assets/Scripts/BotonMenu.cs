using UnityEngine;
using UnityEngine.EventSystems;

public class BotonMenu : MonoBehaviour, IPointerEnterHandler
{
    public MenuPrincipal menu;
    public int indice;

    public void OnPointerEnter(PointerEventData eventData)
    {
        menu.Seleccionar(indice);
    }
}