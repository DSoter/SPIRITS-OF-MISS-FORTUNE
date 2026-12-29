using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    [SerializeField] TransitionController _transition;
    [SerializeField] AudioClip theme;

    void Start()
    {
        StartCoroutine(TitleCoroutine());
    }

    private IEnumerator TitleCoroutine()
    {
        yield return new WaitForSeconds(2f); // Espera 2 segundos antes de desvelar la pantalla de título

        _transition.ToggleState(); // Se revela la pantalla

        while (_transition.IsInTransition) { yield return null; } // Esperar a que termine la animación
        AudioManager.Instance.PlayMusic(theme);

        while(!Input.anyKeyDown || Input.GetKeyDown(KeyCode.Escape) || PauseSystem.BlocksInput || _transition.IsInTransition) { yield return null; } // Esperar a que se pulse cualquier tecla

        AudioManager.Instance.PlaySound("start"); // Activar efecto de sonido
        _transition.ToggleState(); // Se cierra la pantalla

        while (_transition.IsInTransition) { yield return null; } // Espera a que termine la animación

        yield return new WaitForSeconds(1.5f); // Esperar medio segundo de margen

        SceneManager.LoadSceneAsync(SceneNames.Introduction);
    }
}
