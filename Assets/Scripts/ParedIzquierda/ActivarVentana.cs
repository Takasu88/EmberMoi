using UnityEngine;

public class ActivarVentana : MonoBehaviour
{
 [Header("Hijos de Ventana")]
    public GameObject ventana;
    public GameObject ventana2;

    private bool ultimoEstado = false;

    void Start()
    {
        ActualizarVentana(MoverManivela.AguaAbierta);
        ultimoEstado = MoverManivela.AguaAbierta;
    }

    void Update()
    {
        if (ultimoEstado != MoverManivela.AguaAbierta)
        {
            ultimoEstado = MoverManivela.AguaAbierta;
            ActualizarVentana(ultimoEstado);
        }
    }

    void ActualizarVentana(bool aguaAbierta)
    {
        if (ventana != null)
            ventana.SetActive(!aguaAbierta);

        if (ventana2 != null)
            ventana2.SetActive(aguaAbierta);
    }
}
