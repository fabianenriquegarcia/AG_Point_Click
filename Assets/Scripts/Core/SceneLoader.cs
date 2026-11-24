using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public static SceneLoader Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void OnEnable()
    {
        GameEvents.OnSceneTransitionRequested += HandleTransitionRequested;
    }

    private void OnDisable()
    {
        GameEvents.OnSceneTransitionRequested -= HandleTransitionRequested;
    }

    private void HandleTransitionRequested(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }
}
