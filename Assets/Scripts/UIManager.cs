using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{

    public void StartGame()
    {
        SceneManager.LoadScene("ButtonLayout"); // Replace with your game scene name
    }

    public void LoadTutorial()
    {
        SceneManager.LoadScene("Tutorial"); // Replace with your tutorial scene
    }

    public void ShowOutro()
    {
        SceneManager.LoadScene("Outro"); // Replace with your ending/credits scene
    }

    public void QuitGame()
    {
        //SceneManager.LoadScene("Ending"); // Replace with your ending/credits scene
        Debug.Log("Quitting game...");
        Application.Quit();
    }

    public void MainGame()
    {
        Time.timeScale = 1f;
        //SceneManager.LoadScene("MainGame"); // Replace with your ending/credits scene
        SceneManager.LoadScene("MainScene");
    }

    // Paused Menu
    public void ResumePausedGame()
    {
        Time.timeScale = 1f;
        SceneManager.UnloadSceneAsync("PauseMenu");
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void PauseToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("TitleScreen"); // or your title scene name
    }


    //From Outro
    public void MainMenu()
    {
        SceneManager.LoadScene("TitleScreen"); // or your title scene name
    }

}
