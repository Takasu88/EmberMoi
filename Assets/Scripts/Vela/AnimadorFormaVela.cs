using UnityEngine;

public class AnimadorFormaVela : MonoBehaviour
{
    public GameObject Circle_A;
    public GameObject Circle_B;
    public GameObject Circle_C;

    public float tiempoCambio = 0.08f;

    int indice;
    float timer;

    void Start()
    {
        Mostrar(0);
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= tiempoCambio)
        {
            timer = 0f;

            indice++;

            if (indice > 2)
                indice = 0;

            Mostrar(indice);
        }
    }

    void Mostrar(int i)
    {
        Circle_A.SetActive(i == 0);
        Circle_B.SetActive(i == 1);
        Circle_C.SetActive(i == 2);
    }
}