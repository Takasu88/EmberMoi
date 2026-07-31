using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class FadeManager : MonoBehaviour
{
    public Image imagenNegra;

    public IEnumerator FadeOut()
    {
        float t = 0;

        while (t < 1)
        {
            t += Time.deltaTime * 5f;

            Color c = imagenNegra.color;
            c.a = Mathf.Lerp(0, 1, t);
            imagenNegra.color = c;

            yield return null;
        }
    }

    public IEnumerator FadeIn()
    {
        float t = 0;

        while (t < 1)
        {
            t += Time.deltaTime * 5f;

            Color c = imagenNegra.color;
            c.a = Mathf.Lerp(1, 0, t);
            imagenNegra.color = c;

            yield return null;
        }
    }
}