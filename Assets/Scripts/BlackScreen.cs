using UnityEngine;

public class BlackScreen : MonoBehaviour
{
    [SerializeField] private Cambiar_Escena sceneController;
    
    private void ConfirmeBlackScreen()
    {
        sceneController.BlackScreen();
    }
}
