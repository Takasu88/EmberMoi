using UnityEngine;

[CreateAssetMenu(fileName = "NIVEL", menuName = "Scriptable Objects/NIVEL")]
public class NIVEL : ScriptableObject
{
    [Header("Información del nivel")]
    [Tooltip("Indica si este conjunto de escenas corresponde a una zona jugable, para activar o desactivar el UI")]
    public bool Gameplay;
    public string[] Escenas;
}
