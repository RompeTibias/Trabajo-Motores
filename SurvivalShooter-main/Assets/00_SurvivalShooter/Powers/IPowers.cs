using UnityEngine;

public class IPowers : MonoBehaviour
{
    [Header("Datos del poder")]
    [SerializeField] private Sprite powerSprite;
    [SerializeField] private string powerName;
    [TextArea][SerializeField] private string powerDesc;
    [SerializeField] private int timesMax;

    private AllPowersController powersController;

    void Start()
    {
        powersController = FindObjectOfType<AllPowersController>();
    }

    public Sprite PowerSprite => powerSprite;
    public string PowerName => powerName;
    public string PowerDesc => powerDesc;
    public int TimesMax => timesMax;

    public bool EsSeleccionable()
    {
        return timesMax > 0;
    }

    public void ActivarPoder()
    {
        if (powersController == null)
        {
            Debug.LogError("No se encontró el AllPowersController en la escena.");
            return;
        }

        if (timesMax <= 0)
        {
            Debug.LogWarning(powerName + " ya no se puede seleccionar.");
            return;
        }

        timesMax--;
        powersController.ActivarPoder(powerName);

        if (timesMax <= 0)
        {
            gameObject.SetActive(false);
        }
    }
}