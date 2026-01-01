using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class Gameplay : MonoBehaviour
{
    public bool isDead = false;
    [Header("RandomVars")]
    private const string OutroSceneName = "Outro";

    [Header("Pause Menu")]
    private bool _isPaused = false;
    private const string PauseSceneName = "PauseMenu";

    [Header("Objectives UI")]
    public bool gameCompleted = false;

    [SerializeField] private RadioController radioController;
  

    // Update is called once per frame
    void Update()
    {

        if (radioController != null && radioController.foundBunker)
        {
            Debug.Log("Game Completed");
            gameCompleted = true;
            StartCoroutine(DelayedGameCompleted());
            //GameCompleted();
        }

        #if ENABLE_INPUT_SYSTEM
            if (Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                TogglePauseScene();
            }
        #endif

    }

    public void GameCompleted()
        {
            gameCompleted = true;
            Time.timeScale = 0f;
            SceneManager.LoadScene(OutroSceneName, LoadSceneMode.Single);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            return;
        }

    private System.Collections.IEnumerator DelayedGameCompleted()
    {
        yield return new WaitForSeconds(3f); // Delay for 5 seconds in real time
        GameCompleted();
    }

    

    private void TogglePauseScene()
    {
        _isPaused = !_isPaused;

        if (_isPaused)
        {
            Time.timeScale = 0f;
            SceneManager.LoadScene(PauseSceneName, LoadSceneMode.Additive);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else
        {
            Time.timeScale = 1f;
            SceneManager.UnloadSceneAsync(PauseSceneName);
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    
}
