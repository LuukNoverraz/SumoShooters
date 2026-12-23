using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuController : MonoBehaviour
{
    public GameObject mainMenu;
    public GameObject stageMenu;
    public GameObject settingsMenu;
    public GameObject customization;
    public GameObject players;
    public Renderer[] playerRenderers;
    public StoreController[] colorButtons;
    public Graphic[] pushGraphics;
    public Graphic[] dragGraphics;

    void Start()
    {
        MainMenu();
        ShowColors();
        ShowShootStyle();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            // The back button of a phone closes the game from the main menu
            if (Application.platform == RuntimePlatform.Android && mainMenu.activeSelf) Application.Quit();
            else MainMenu();
        }
    }

    void Open(GameObject menu)
    {
        foreach (GameObject item in new[] { mainMenu, stageMenu, settingsMenu, customization }) item.SetActive(item == menu);
        players.SetActive(menu == customization);
    }

    public void MainMenu() { Open(mainMenu); }
    public void SettingsButton() { Open(settingsMenu); }
    public void CustomizationButton() { Open(customization); }

    public void LocalPlayButton()
    {
        Match.computer = false;
        Open(stageMenu);
    }

    public void ComputerPlayButton()
    {
        Match.computer = true;
        Open(stageMenu);
    }

    // -1 is a random stage
    public void PlayStage(int stage)
    {
        Match.stage = stage;
        SceneManager.LoadScene("LocalMultiplayer");
    }

    public void ShowColors()
    {
        for (int i = 0; i < 2; i++) playerRenderers[i].material.color = Match.GetColor(i + 1);
        foreach (StoreController button in colorButtons) button.ShowChosen();
    }

    public void ShootStylePush()
    {
        Match.ShootStyle = 1.0f;
        ShowShootStyle();
    }

    public void ShootStyleDrag()
    {
        Match.ShootStyle = -1.0f;
        ShowShootStyle();
    }

    // The chosen style is bright, the other one is faded
    void ShowShootStyle()
    {
        bool push = Match.ShootStyle > 0;
        foreach (Graphic item in pushGraphics) item.color = new Color(1, 1, 1, push ? 1f : 0.35f);
        foreach (Graphic item in dragGraphics) item.color = new Color(1, 1, 1, push ? 0.35f : 1f);
    }
}
