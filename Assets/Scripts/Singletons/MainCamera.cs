using UnityEngine;

public class MainCamera : MonoBehaviour
{
    public Camera Camera;
    public static MainCamera Instance { get; private set; } //SINGLETON, para acceder usar -> MainCamera.Instance

    private void Awake()
    {
        // Si ya existe un MainCamera, destruye este.
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        // Este pasa a ser la única instancia.
        Instance = this;

        // Si el objeto debe sobrevivir al cambio de escenas:
        DontDestroyOnLoad(gameObject);
    }
}
