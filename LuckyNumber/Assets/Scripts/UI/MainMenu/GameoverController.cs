using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameoverController : MonoBehaviour
{
    [SerializeField] TransitionController _transition;

    // Update is called once per frame
    void Start()
    {
        StartCoroutine(GameOverCoroutine());
    }

    private IEnumerator GameOverCoroutine()
    {
        yield return new WaitForSeconds(1f); // Espera 2 segundos antes de desvelar la pantalla de título

        _transition.ToggleState(); // Se revela la pantalla

        while (_transition.IsInTransition) { yield return null; } // Esperar a que termine la animación

        while (!Input.anyKeyDown || Input.GetKeyDown(KeyCode.Escape) || PauseSystem.BlocksInput || _transition.IsInTransition) { yield return null; } // Esperar a que se pulse cualquier tecla

        AudioManager.Instance.PlaySound("start"); // Activar efecto de sonido
        _transition.ToggleState(); // Se cierra la pantalla

        while (_transition.IsInTransition) { yield return null; } // Espera a que termine la animación

        RestartProgress();
        yield return new WaitForSeconds(1.0f); // Esperar medio segundo de margen

        SceneManager.LoadSceneAsync(SceneNames.Floor);
    }

    private void RestartProgress()
    {
        GameManager gameManager = FindAnyObjectByType<GameManager>();
        if (gameManager != null)
        {
            gameManager.ResetProgress();
        }
    }
}
