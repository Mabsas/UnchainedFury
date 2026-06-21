using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour
{
    public static PauseMenu Instance;
    [Header("UI")]
    public GameObject pausePanel;           // panel with “PAUSED” + Resume button
    [Header("Input")]
    public KeyCode toggleKey = KeyCode.Escape;

    bool isPaused = false;

    void Awake()
    {
        if (Instance && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        if (pausePanel) pausePanel.SetActive(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(toggleKey))
        {
            if (!isPaused && Time.timeScale > 0.0001f) Pause();   // don’t unpause death menus
            else if (isPaused) Resume();
        }
    }

    public void Pause()
    {
        isPaused = true;
        if (pausePanel) pausePanel.SetActive(true);
        Time.timeScale = 0f;
        AudioListener.pause = true;

        var es = EventSystem.current;
        if (es && pausePanel)
        {
            var first = pausePanel.GetComponentInChildren<Selectable>();
            if (first) es.SetSelectedGameObject(first.gameObject);
        }
    }

    public void Resume()
    {
        isPaused = false;
        if (pausePanel) pausePanel.SetActive(false);
        Time.timeScale = 1f;
        AudioListener.pause = false;
    }

    void OnDestroy()
    {
        if (Instance == this) { Time.timeScale = 1f; AudioListener.pause = false; }
    }
}
