using UnityEngine;
using UnityEngine.SceneManagement;

public class DeathPanelUI : MonoBehaviour
{
    // Called when Retry button is pressed
    public void RetryLevel()
    {
        Time.timeScale = 1f; // unfreeze the game
        SceneManager.LoadScene(SceneManager.GetActiveScene().name); // reload current scene
    }

    // Called when Quit button is pressed
    public void QuitGame()
    {
        Time.timeScale = 1f; // unfreeze (so if you restart, it works)
        Application.Quit();  // closes the game

#if UNITY_EDITOR
        // if running in Unity editor, stop play mode
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
