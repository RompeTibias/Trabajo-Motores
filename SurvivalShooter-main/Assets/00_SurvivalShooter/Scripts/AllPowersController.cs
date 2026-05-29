using UnityEngine;

public class AllPowersController : MonoBehaviour
{
    PlayerController playerController;
    PowerManager powerManager;
    PlayerBehaviour playerBehaviour;
    void Start()
    {
        playerController = FindObjectOfType<PlayerController>();
        powerManager = FindObjectOfType<PowerManager>();
        playerBehaviour = FindObjectOfType<PlayerBehaviour>();
    }

    void Update()
    {

    }

    public void ActivarPoder(string p)
    {
        switch (p)
        {
            case "Uzi":
                playerController.weaponss[2] = true;
                break;

            case "Revolver":
                playerController.weaponss[3] = true;
                break;

            case "Shotgun":
                playerController.weaponss[1] = true;
                break;

            case "Vida":
                playerBehaviour.maxLife =+ 50;
                playerBehaviour.currentLife = playerBehaviour.maxLife;
                break;

            case "Speed":
                playerController.agent.speed += 2f;
                break;

            case "Dash":
                playerController.canDash = true;
                break;

            default:
                Debug.LogWarning("Tipo de poder no reconocido.");
                break;
        }
        Time.timeScale = 1f;
        powerManager.ClosePowers();
    }
}