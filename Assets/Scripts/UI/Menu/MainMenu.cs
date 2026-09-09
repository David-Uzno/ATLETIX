using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    private const string GameplaySceneName = "Level";

    [SerializeField] private GameObject _mainMenu;
    [SerializeField] private GameObject _selectMenu;
    [SerializeField] private GameObject _optionsMenu;
    [SerializeField] private GameObject _creditsMenu;

    public void OpenSelectPanel()
    {
        SceneManager.LoadScene(GameplaySceneName);
    }

    public void ReturnSelectPanel()
    {
        _mainMenu.SetActive(true);
        _selectMenu.SetActive(false);
    }

    public void OpenOptionsPanel()
    {
        _mainMenu.SetActive(false);
        _optionsMenu.SetActive(true);
    }

    public void ReturnOptionsPanel()
    {
        _mainMenu.SetActive(true);
        _optionsMenu.SetActive(false);
    }

    public void OpenCreditsPanel()
    {
        _mainMenu.SetActive(false);
        _creditsMenu.SetActive(true);
    }

    public void ReturnCreditsPanel()
    {
        _mainMenu.SetActive(true);
        _creditsMenu.SetActive(false);
    }

    public void QuitGame()
    {
        Application.Quit(); 
    }
}
