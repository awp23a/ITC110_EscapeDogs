using UnityEngine;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour
{
    public PlayerController player;
    Canvas pauseMenu;
    GraphicRaycaster pauseRaycaster;
    public GameObject options;
    Canvas optionsMenu;
    GraphicRaycaster optionsRaycaster;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // store these references for easy use later
        pauseMenu = GetComponent<Canvas>();
        pauseRaycaster = GetComponent<GraphicRaycaster>();
        optionsMenu = options.GetComponent<Canvas>();
        optionsRaycaster = options.GetComponent<GraphicRaycaster>();

        // immediately toggle all of them off
        pauseMenu.enabled = false;
        pauseRaycaster.enabled = false;
        optionsMenu.enabled = false;
        optionsRaycaster.enabled = false;
    }

    public void Resume()
    {
        // on resume, let the player know we've resumed and toggle everything off
        player.isPaused = false;
        pauseMenu.enabled = false;
        pauseRaycaster.enabled = false;
        optionsMenu.enabled = false;
        optionsRaycaster.enabled = false;
    }

    public void Options()
    {
        // swap from the pause menu to the options menu
        pauseMenu.enabled = false;
        pauseRaycaster.enabled = false;
        optionsMenu.enabled = true;
        optionsRaycaster.enabled = true;
    }

    public void OptionsBack()
    {
        // swap from the options menu to the pause menu
        pauseMenu.enabled = true;
        pauseRaycaster.enabled = true;
        optionsMenu.enabled = false;
        optionsRaycaster.enabled = false;
    }

    public void Abandon()
    {
        // immediately fail the player
        player.hp = 0;
        player.gameManager.hud.UpdateHealth();
    }

    public void ExitGame()
    {
        // quit the game; if we implement saving dogs, then make sure we save the top 5 slots
        Debug.Log("Quit Game!");
        Application.Quit();
    }
}
