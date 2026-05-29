using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PanelGenerador : MonoBehaviour
{
    [Header("Referencias UI")]
    [SerializeField] private TMP_Text tituloText;
    [SerializeField] private TMP_Text descripcionText;
    [SerializeField] private Image iconoImage;

    private IPowers powerData;

    private void Start()
    {
        powerData = GetComponent<IPowers>();

        if (powerData == null)
        {
            Debug.LogError("No se encontró un componente IPowers en este panel.");
            return;
        }

        ConfigurarPanel(powerData.PowerName, powerData.PowerDesc, powerData.PowerSprite);
    }

    public void ConfigurarPanel(string titulo, string descripcion, Sprite sprite)
    {
        tituloText.text = titulo;
        descripcionText.text = descripcion;
        iconoImage.sprite = sprite;
    }
}