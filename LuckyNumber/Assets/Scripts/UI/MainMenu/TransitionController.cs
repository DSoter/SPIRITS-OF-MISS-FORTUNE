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

}
