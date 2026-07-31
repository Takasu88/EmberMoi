using UnityEngine;

public class PasilloSC : MonoBehaviour
{
    [SerializeField]private NIVEL escenaFinal;
    private void OnMouseUp()
    {
        Cambiar_Escena.Instance.ActualizarNivel(escenaFinal);
    }
}
