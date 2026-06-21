using UnityEngine;
using UnityEngine.SceneManagement;  // for loading scenes

public class LevelExit : MonoBehaviour
{
    [SerializeField] private string nextLevelName = "level3"; // set this in Inspector

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) // only trigger with Player
        {
            Debug.Log("Player reached level exit, loading next scene...");
            SceneManager.LoadScene(nextLevelName);
        }
    }
}
