using UnityEngine;

public class AnimadorFormaVelaM : MonoBehaviour
{
    public GameObject Circle_A;
    public GameObject Circle_B;
    public GameObject Circle_C;

    public float tiempoCambio = 0.08f;

    private readonly int[] secuencia = { 0, 1, 2, 1 };

    int indice = 0;
    float timer;

    void Start()
    {
        Mostrar(secuencia[indice]);
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= tiempoCambio)
        {
            timer = 0f;

            indice++;

            if (indice >= secuencia.Length)
                indice = 0;

            Mostrar(secuencia[indice]);
        }
    }

    void Mostrar(int i)
    {
        Circle_A.SetActive(i == 0);
        Circle_B.SetActive(i == 1);
        Circle_C.SetActive(i == 2);
    }
}