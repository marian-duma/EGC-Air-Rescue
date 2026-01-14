using UnityEngine;
using UnityEngine.SceneManagement; // Required for switching scenes

public class MainMenuController : MonoBehaviour
{
    // Make sure the name matches your actual game scene exactly!
    public string game = "Harta";
    public string shopSceneName = "Shop";

    public void PlayGame()
    {
        SceneManager.LoadScene(game);
    }
    public void EnterShop()
    {
        SceneManager.LoadScene(shopSceneName);
    }
    public void QuitGame()
    {
        Debug.Log("Player has quit the game.");
        Application.Quit();
    }
}