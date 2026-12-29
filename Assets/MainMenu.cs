using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private UIManager uiManager;
    [SerializeField] private GameObject mainMenu;
    [SerializeField] private GameObject settings;

    private void Awake()
    {
        if (mainMenu != null) mainMenu.gameObject.SetActive(true);
        if (settings != null) settings.gameObject.SetActive(false);
    }
    public void OnStartClick()
    {
        // Logic to start the game
        Debug.Log("Game Started");
        // Load the first scene or initialize game state
        Time.timeScale = 1f;
        SceneManager.LoadScene("Level1");
    }

    public void OnExitClick()
    {
        // Logic to open options menu
        Debug.Log("Options Menu Opened");
        Time.timeScale = 1f;
        // Show options UI or settings panel
        Application.Quit();
    }

    public void OnReturnMenuClick()
    {
        // Logic to start the game
        Debug.Log("return to Main Menu");
        Time.timeScale = 1f;
        // Load the first scene or initialize game state
        SceneManager.LoadScene("MainMenu");
    }

    public void OnTryAgainClick()
    {
        // Logic to restart the game
        Debug.Log("Game Restarted");
        Time.timeScale = 1f;
        // Reload the current scene or reset game state
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ShowMainMenu()
    {
        if (mainMenu != null) mainMenu.gameObject.SetActive(true);
        if (settings != null) settings.gameObject.SetActive(false);
    }

    public void ShowSettings()
    {
        if (mainMenu != null) mainMenu.gameObject.SetActive(false);
        if (settings != null) settings.gameObject.SetActive(true);
    }
}
