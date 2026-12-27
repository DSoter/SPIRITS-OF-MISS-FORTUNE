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

    public void ExitScene(int sceneId)
    {
        GameManager.Instance.BeginTransition();
        StartCoroutine(OnExitCoroutine(sceneId));
    }

    private IEnumerator OnExitCoroutine(int sceneId) 
    {
        transition.ToggleState();
        yield return new WaitForSeconds(1f);

        SceneManager.LoadScene(sceneId);
    }
}
