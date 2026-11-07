using UnityEngine;
using UnityEngine.UI;

public class TransitionController : MonoBehaviour
{
    private Animator _animator;

    void Awake()
    {
        _animator = GetComponent<Animator>();
    }

    public void ToggleState()
    {
        _animator.SetTrigger("Toggle");
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && !_animator.IsInTransition(0))
        {
            ToggleState();
        }
    }

}
