using System.Collections;
using UnityEditor.TerrainTools;
using UnityEngine;
using UnityEngine.UI;

public class PlayerBehaviour : MonoBehaviour
{
    [Header("Vida")]
    public int maxLife = 100;
    public int currentLife;

    [Header("Experiencia")]
    public int level = 1;
    public int currentXP = 0;
    public int xpToNextLevel = 100;

    [Header("UI")]
    public Slider lifeBar;
    public Slider xpBar;
    public TMPro.TextMeshProUGUI levelText;

    PowerManager powerManager;
    GameData gameData;

    void Start()
    {
        currentLife = maxLife;
        UpdateUI();
        powerManager = FindObjectOfType<PowerManager>();
    }

    public void TakeDamage(int damage)
    {
        currentLife -= damage;
        if (currentLife < 0) currentLife = 0;

        UpdateUI();

        if (currentLife <= 0)
        {
            Debug.Log("Jugador muerto");
        }
    }

    public void GainXP(int amount)
    {
        currentXP += amount;

        while (currentXP >= xpToNextLevel)
        {
            currentXP -= xpToNextLevel;
            LevelUp();
        }

        UpdateUI();
    }

    void LevelUp()
    {
        level++;
        xpToNextLevel += 50;
        UpdateUI();
        Time.timeScale = 0f; // Pausa el juego
        powerManager.PowerSelect(); // Muestra el menú de selección de poderes
        Debug.Log("Nivel actual: " + level);
    }

    void UpdateUI()
    {
        if (lifeBar != null)
        {
            lifeBar.maxValue = maxLife;
            lifeBar.value = currentLife;
        }

        if (xpBar != null)
        {
            xpBar.maxValue = xpToNextLevel;
            xpBar.value = currentXP;
        }

        if (levelText != null)
        {
            levelText.text = "Nivel: " + level;
        }
    }

    private void Update()
    {
        if (currentLife <= 0)
        {
            SaveSystem.DeleteSave();
            gameData.Reset();
            UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
        }
    }
}