using UnityEngine;

public class GameOverManager : MonoBehaviour
{
    [SerializeField] private GameObject deathPanel;

    public void ShowDeathPanel()
    {
        if (deathPanel != null)
        {
            deathPanel.SetActive(true); // turn it on
            Time.timeScale = 0f;        // freeze everything
        }
    }

    public void HideDeathPanel()
    {
        if (deathPanel != null)
            deathPanel.SetActive(false);

        // Resume the game
        Time.timeScale = 1f;
    }
}
