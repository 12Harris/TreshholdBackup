using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;


delegate void MenuAction();

class MenuSystem
{
    private Dictionary<string, MenuAction> menuItems = new Dictionary<string, MenuAction>();

    public void AddMenuItem(string command, MenuAction action)
    {
        menuItems[command] = action;
    }

    public void ExecuteMenuAction(string command)
    {
        if (menuItems.TryGetValue(command, out MenuAction action))
        {
            action();
        }
    }
} 

public class MainMenu : MonoBehaviour
{

    public GameObject SettingsPanel;

    private MenuSystem _menuSystem = new MenuSystem();

    void Start()
    {
        SettingsPanel.SetActive(false);
        _menuSystem.AddMenuItem("OpenSettingsPanel", () => GameEvents.OpenedSettingsPanel());
        _menuSystem.AddMenuItem("CloseSettingsPanel", () => GameEvents.ClosedSettingsPanel());

    }

    public void OpenSettingsPanel()
    {
        SettingsPanel.SetActive(true);
        _menuSystem.ExecuteMenuAction("OpenSettingsPanel");
    }

    public void CloseSettingsPanel()
    {
        SettingsPanel.SetActive(false);
        _menuSystem.ExecuteMenuAction("ClosedSettingsPanel");
    }

    public void PlayGame()
    {
        SceneManager.LoadScene(1);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
