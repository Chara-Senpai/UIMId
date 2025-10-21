using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayBackQuit : MonoBehaviour
{
    public void StartGameButton()
    {

        SceneManager.LoadScene("Almanac");

    }

    public void ExitGameButton()
    {

        Application.Quit();

    }
    
    public void MainMenuButton()
    {

        SceneManager.LoadScene("Main Menu");

    }
}
