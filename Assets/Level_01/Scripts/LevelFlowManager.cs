using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelFlowManager : MonoBehaviour
{
    public static LevelFlowManager Instance { get; private set; }

    [Header("Refs")]
    public WaveManager waveManager;   // assign your WaveManager in the scene
    public GameObject goalMarker;     // the visual (arrow/flag). Keep INACTIVE at start
    public Collider2D goalTrigger;    // BoxCollider2D set to IsTrigger. Keep DISABLED at start
    public CanvasGroup fadeCanvas;    // full-screen black Image with CanvasGroup
    public GameObject deathPanel;     // UI panel with Retry/Quit buttons

    [Header("Next Level")]
    public string nextSceneName = "Level2"; // must match Build Settings
    public float cutsceneDuration = 2.0f;   // how long we sit on black (seconds)

    Transform hero;
    L1_HeroKnight heroCtrl;
    HeroCombat heroCombat;

    void Awake()
    {
        if (Instance && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    void Start()
    {
        var p = GameObject.FindGameObjectWithTag("Player");
        if (p) { hero = p.transform; heroCtrl = p.GetComponent<L1_HeroKnight>(); heroCombat = p.GetComponent<HeroCombat>(); }

        if (goalMarker) goalMarker.SetActive(false);
        if (goalTrigger) goalTrigger.enabled = false;
        if (deathPanel) deathPanel.SetActive(false);
        if (fadeCanvas) fadeCanvas.alpha = 0f;

        if (waveManager) waveManager.AllWavesCleared += OnAllWavesCleared;
        HeroCombat.OnHeroDied += OnHeroDied;
    }

    void OnDestroy()
    {
        if (waveManager) waveManager.AllWavesCleared -= OnAllWavesCleared;
        HeroCombat.OnHeroDied -= OnHeroDied;
    }

    // --- waves finished ---
    void OnAllWavesCleared()
    {
        if (goalMarker) goalMarker.SetActive(true);
        if (goalTrigger) goalTrigger.enabled = true;
    }

    // called by GoalTrigger when hero enters
    public void OnGoalReached()
    {
        if (goalTrigger) goalTrigger.enabled = false;
        StartCoroutine(CutsceneThenLoad());
    }

    IEnumerator CutsceneThenLoad()
    {
        SetHeroControl(false);
        yield return StartCoroutine(Fade(0f, 1f, 0.6f));   // fade to black
        yield return new WaitForSeconds(cutsceneDuration); // cutscene window
        SceneManager.LoadScene(nextSceneName);             // go to Level 2
    }

    void SetHeroControl(bool enabled)
    {
        if (heroCtrl) heroCtrl.enabled = enabled;
        if (heroCombat) heroCombat.enabled = enabled;
        if (hero && !enabled)
        {
            var rb = hero.GetComponent<Rigidbody2D>();
            if (rb) rb.linearVelocity = Vector2.zero;
        }
    }

    IEnumerator Fade(float from, float to, float time)
    {
        if (!fadeCanvas) yield break;
        float t = 0f; fadeCanvas.blocksRaycasts = true;
        while (t < time)
        {
            t += Time.unscaledDeltaTime;
            fadeCanvas.alpha = Mathf.Lerp(from, to, t / time);
            yield return null;
        }
        fadeCanvas.alpha = to;
        fadeCanvas.blocksRaycasts = (to > 0.99f);
    }

    // --- hero death ---
    void OnHeroDied() { StartCoroutine(ShowDeathMenu()); }

    IEnumerator ShowDeathMenu()
    {
        yield return new WaitForSeconds(0.5f); // let death anim start
        if (deathPanel) deathPanel.SetActive(true);
        Time.timeScale = 0f; // pause game under the menu
    }

    // UI buttons
    public void Retry()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void QuitGame()
    {
        Time.timeScale = 1f;
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
