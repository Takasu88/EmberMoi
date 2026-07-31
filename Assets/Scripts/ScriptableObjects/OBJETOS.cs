using UnityEngine;

[CreateAssetMenu(fileName = "OBJETOS", menuName = "Scriptable Objects/OBJETOS")]
public class OBJETOS : ScriptableObject
{
    [Header("Atributos principales")]
    public string nombreObjeto;
    public Sprite sprite1;
    public string descripción;
    [Header("Inspeccionar")]
    public Sprite sprite2;
    [Header("Destruir")]
    public bool destructible;
    public OBJETOS destructor;
    public OBJETOS objetoDestruido;
    [Header("Mezclas")]
    public bool mezclable;
    public OBJETOS objeto2;
    public OBJETOS resultado;

    [Header("Lectura")]
    public bool esLeible;
    // Asegúrate de poner esto dentro de tu clase OBJETOS
    [Tooltip("Indica si al hacer click en este objeto se debe abrir un panel")]
    public bool abrePanel;

    [TextArea(8, 20)]
    public string texto;
}
