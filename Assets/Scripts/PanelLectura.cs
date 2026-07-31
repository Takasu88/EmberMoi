using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PanelLectura : MonoBehaviour
{
    public static PanelLectura Instance;

    [SerializeField] GameObject panel;
    [SerializeField] TMP_Text texto;
    [SerializeField] ScrollRect scrollRect;

    private void Awake()
    {
        Instance = this;
        panel.SetActive(false);
    }

    private void Update()
    {
        if (panel.activeSelf && Input.GetKeyDown(KeyCode.Escape))
        {
            panel.SetActive(false);
        }
    }

    public void MostrarTexto(string nuevoTexto)
    {
        panel.SetActive(true);

        texto.text = nuevoTexto;

        Canvas.ForceUpdateCanvases();

        LayoutRebuilder.ForceRebuildLayoutImmediate(texto.rectTransform);
        LayoutRebuilder.ForceRebuildLayoutImmediate(panel.GetComponent<RectTransform>());

        Debug.Log("Altura texto: " + texto.preferredHeight);
        Debug.Log("Altura rect: " + texto.rectTransform.rect.height);

        scrollRect.verticalNormalizedPosition = 1f;
    }
}