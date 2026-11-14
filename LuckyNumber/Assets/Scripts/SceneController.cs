using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneController : MonoBehaviour
{
    [SerializeField] private TransitionController transition;

    void Start()
    {
        StartCoroutine(OnStartCoroutine());
    }

    private IEnumerator OnStartCoroutine()
    {
        yield return new WaitForSeconds(1f);
        transition.ToggleState();
    }

    public void ExitScene(int sceneId)
    {
        StartCoroutine(OnExitCoroutine(sceneId));
    }

    private IEnumerator OnExitCoroutine(int sceneId) 
    {

        FindAnyObjectByType<PreviewManager>().CleanLastPreview();
        // COMPLETAR: BLOQUEAR MOVIMIENTO DEL JUGADOR
        transition.ToggleState();
        yield return new WaitForSeconds(1f);

        SceneManager.LoadScene(sceneId);
    }
}
