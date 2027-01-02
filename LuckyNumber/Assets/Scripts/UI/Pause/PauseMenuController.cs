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
    [SerializeField] private Button glossaryButton;
    [SerializeField] private GlossaryPanel glossaryPanel;

    private void Awake()
    {
        resumeButton.onClick.AddListener(PauseSystem.Resume);
        optionsButton.onClick.AddListener(() => optionsPanel.SetActive(true));
        menuButton.onClick.AddListener(PauseSystem.ReturnToMenu);
        optionsPanel.SetActive(false);
        glossaryButton.onClick.AddListener(() => glossaryPanel.gameObject.SetActive(true));
        glossaryPanel.Closed += () => glossaryPanel.gameObject.SetActive(false);
        glossaryPanel.gameObject.SetActive(false);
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

    // Escape closes the glossary or the options first
    public void Back()
    {
        if (glossaryPanel.gameObject.activeSelf)
            glossaryPanel.gameObject.SetActive(false);
        else if (optionsPanel.activeSelf)
            optionsPanel.SetActive(false);
        else
            PauseSystem.Resume();
    }
}
