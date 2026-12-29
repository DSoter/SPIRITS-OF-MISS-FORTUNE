using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

// Buttons of the pause scene, which is loaded on top of the current one
public class PauseMenuController : MonoBehaviour
{
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button optionsButton;
    [SerializeField] private Button menuButton;
    [SerializeField] private GameObject optionsPanel;

    private void Awake()
    {
        resumeButton.onClick.AddListener(PauseSystem.Resume);
        optionsButton.onClick.AddListener(() => optionsPanel.SetActive(true));
        menuButton.onClick.AddListener(PauseSystem.ReturnToMenu);
        optionsPanel.SetActive(false);
        PauseSystem.Register(this);
    }

    private void Start()
    {
        // Some scenes have no EventSystem, and without it the buttons can't be clicked
        if (EventSystem.current == null)
        {
            new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule))
                .transform.SetParent(transform, false);
        }
    }

    // Escape closes the options first
    public void Back()
    {
        if (optionsPanel.activeSelf)
            optionsPanel.SetActive(false);
        else
            PauseSystem.Resume();
    }
}
