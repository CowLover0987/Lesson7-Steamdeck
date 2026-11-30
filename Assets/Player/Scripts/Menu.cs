using NUnit;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class Menu : MonoBehaviour
{
    public GameObject menu;
    public GameObject pointUI;
    public GameObject startButton;
    public GameObject timer;
    public GameObject menuButon;

    public PlayerController playerController;

    void Start()
    {
        playerController.GetComponent<PlayerInput>().enabled = false;

        pointUI.SetActive(false);
        EventSystem.current.SetSelectedGameObject(startButton);

        timer.SetActive(false);

        menuButon.SetActive(false);
    }

    public void StartGame()
    {
        playerController.GetComponent<PlayerInput>().enabled = true;

        menu.SetActive(false);
        pointUI.SetActive(true);

        timer.SetActive(true);
        menuButon.SetActive(true);
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    public void OpenMenu()
    {
        playerController.GetComponent<PlayerInput>().enabled = false;

        menu.SetActive(true);
        pointUI.SetActive(false);
        menuButon.SetActive(false);
    }
}
