using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneController : MonoBehaviour
{
    [SerializeField] private TransitionController transition;

    void Start()
    {
        GameManager.Instance.previewManager.CleanLastPreview(); // Limpiar los previews de la escena anterior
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
        // COMPLETAR: BLOQUEAR MOVIMIENTO DEL JUGADOR
        transition.ToggleState();
        yield return new WaitForSeconds(1f);

        SceneManager.LoadScene(sceneId);
    }
}
