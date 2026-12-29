using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// Listens to the Escape key in every scene. It creates itself, so no scene needs to have it
public class PauseSystem : MonoBehaviour
{
    public static bool IsPaused { get; private set; }

    // Also true during the frame of Resume, so its click or key doesn't reach the game
    public static bool BlocksInput => IsPaused || Time.frameCount == resumeFrame;

    private static PauseMenuController menu;
    private static float previousTimeScale;
    private static int resumeFrame = -1;
    private static bool isLeaving;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Create()
    {
        IsPaused = false;
        isLeaving = false;
        resumeFrame = -1;

        GameObject system = new GameObject(nameof(PauseSystem));
        DontDestroyOnLoad(system);
        system.AddComponent<PauseSystem>();
    }

    private void OnEnable() => SceneManager.sceneLoaded += OnSceneLoaded;
    private void OnDisable() => SceneManager.sceneLoaded -= OnSceneLoaded;

    private void Update()
    {
        if (Keyboard.current == null || !Keyboard.current.escapeKey.wasPressedThisFrame || isLeaving) { return; }

        if (SceneManager.GetActiveScene().name == SceneNames.MainMenu)
        {
            Quit();
        }
        else if (IsPaused)
        {
            if (menu != null) { menu.Back(); }
        }
        else if (CanPause())
        {
            Pause();
        }
    }

    // A level that is appearing or disappearing can't be paused
    private bool CanPause()
    {
        GameManager gameManager = FindAnyObjectByType<GameManager>();
        return gameManager == null || !gameManager.IsInTransition || FindAnyObjectByType<SceneController>() == null;
    }

    private void Pause()
    {
        IsPaused = true;
        previousTimeScale = Time.timeScale;     // It is already 0 in the selection scenes
        Time.timeScale = 0f;
        SceneManager.LoadSceneAsync(SceneNames.PauseMenu, LoadSceneMode.Additive);
    }

    public static void Register(PauseMenuController controller) => menu = controller;

    public static void Resume()
    {
        if (!IsPaused || menu == null) { return; }

        SceneManager.UnloadSceneAsync(menu.gameObject.scene);
        menu = null;
        IsPaused = false;
        resumeFrame = Time.frameCount;
        Time.timeScale = previousTimeScale;
    }

    // The game stays paused until the menu is loaded, so nothing else happens in the level
    public static void ReturnToMenu()
    {
        if (isLeaving) { return; }

        isLeaving = true;
        SceneManager.LoadScene(SceneNames.MainMenu);
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (mode != LoadSceneMode.Single) { return; }

        if (isLeaving)
        {
            ResetGame();
            isLeaving = false;
        }

        if (IsPaused)
        {
            IsPaused = false;
            menu = null;
            Time.timeScale = 1f;
        }
    }

    // Like after dying. The manager is also destroyed, so the introduction finds the game as the first time
    private void ResetGame()
    {
        GameManager gameManager = FindAnyObjectByType<GameManager>();
        if (gameManager == null) { return; }

        gameManager.ResetProgress();
        DestroyImmediate(gameManager.gameObject);
    }

    private static void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
