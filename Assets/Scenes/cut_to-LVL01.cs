using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;

public class CutToLevel01 : MonoBehaviour
{
    [Header("References")]
    [Tooltip("PlayableDirector that runs the cutscene Timeline.")]
    public PlayableDirector director;

    [Header("Scene Settings")]
    [Tooltip("The name of the next scene to load.")]
    public string nextSceneName = "level1";

    [Tooltip("Allow skipping the cutscene by pressing any key.")]
    public bool allowSkip = true;

    private bool loading;

    void Awake()
    {
        // Auto-assign if not set in Inspector
        if (director == null)
            director = GetComponent<PlayableDirector>();
    }

    void OnEnable()
    {
        if (director != null)
            director.stopped += OnTimelineFinished;
    }

    void OnDisable()
    {
        if (director != null)
            director.stopped -= OnTimelineFinished;
    }

    void Update()
    {
        if (allowSkip && !loading && Input.anyKeyDown)
        {
            LoadNextScene();
        }
    }

    private void OnTimelineFinished(PlayableDirector obj)
    {
        if (!loading)
            LoadNextScene();
    }

    private void LoadNextScene()
    {
        loading = true;
        SceneManager.LoadScene(nextSceneName);
    }
}
