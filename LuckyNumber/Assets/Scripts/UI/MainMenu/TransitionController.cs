using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class TransitionController : MonoBehaviour
{
    private Animator _animator;

    public bool IsInTransition
    {
        get
        {
            return _animator.IsInTransition(0);
        }
    }

    void Awake()
    {
        _animator = GetComponent<Animator>();
    }

    public void ToggleState()
    {
        _animator.SetTrigger("Toggle");
    }

    public IEnumerator ToggleStateAndWait()
    {
        ToggleState();
        yield return null;      // The animator starts the transition on its next update

        while (IsInTransition) { yield return null; }
    }

}
