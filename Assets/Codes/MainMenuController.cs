using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    public void PlayGame()
    {
        // Loads the next scene in the Build Settings list (Index 1)
        SceneManager.LoadScene("GameScene");
    }

    public void QuitGame()
    {
        Debug.Log("Game Quit!"); // Confirms the button works inside the Unity Editor
        Application.Quit();
    }
}
