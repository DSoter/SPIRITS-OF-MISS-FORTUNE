using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneController : MonoBehaviour
{
    [SerializeField] private TransitionController transition;

    void Start()
    {
        GameManager.Instance.BeginTransition();
        GameManager.Instance.previewManager.CleanLastPreview(); // Limpiar los previews de la escena anterior
        StartCoroutine(OnStartCoroutine());
    }

    private IEnumerator OnStartCoroutine()
    {
        yield return new WaitForSeconds(1f);
        yield return transition.ToggleStateAndWait();

        GameManager.Instance.EndTransition();
    }

    // The stairs of the hand-made scenes give the build index of their target
    public void ExitScene(int sceneId)
    {
        ExitScene(SceneUtility.GetScenePathByBuildIndex(sceneId));
    }

    public void ExitScene(string sceneName)
    {
        GameManager.Instance.BeginTransition();
        StartCoroutine(OnExitCoroutine(sceneName));
    }

    private IEnumerator OnExitCoroutine(string sceneName) 
    {
        transition.ToggleState();
        yield return new WaitForSeconds(1f);

        SceneManager.LoadScene(sceneName);
    }
}
