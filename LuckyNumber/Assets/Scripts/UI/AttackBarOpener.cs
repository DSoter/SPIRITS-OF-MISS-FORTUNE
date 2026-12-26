using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;

// Keeps an attack bar unfolded while any of its hover areas is pointed at, or until its key is pressed again
public class AttackBarOpener : MonoBehaviour
{
    [SerializeField] private AttackBar bar;
    [SerializeField] private HoverTrigger[] hoverAreas;
    [Tooltip("Hint of the key. It is only visible while this component is enabled.")]
    [SerializeField] private CanvasGroup keyHint;
    [Tooltip("Seconds without hover before folding, so that moving between pieces keeps the bar open.")]
    [SerializeField, Min(0f)] private float foldDelay = 0.1f;

    private InputActions actions;
    private Tween pendingFold;
    private bool isPinned;                  // Kept open with the key

    private bool IsHovered => Array.Exists(hoverAreas, area => area.IsHovered);

    private void Awake()
    {
        actions = new InputActions();
    }

    private void OnEnable()
    {
        foreach (HoverTrigger area in hoverAreas)
            area.HoverChanged += OnHoverChanged;

        actions.UI.ToggleAttackBar.performed += OnTogglePressed;
        actions.UI.Enable();
        keyHint.alpha = 1f;
    }

    private void OnDisable()
    {
        foreach (HoverTrigger area in hoverAreas)
            area.HoverChanged -= OnHoverChanged;

        actions.UI.ToggleAttackBar.performed -= OnTogglePressed;
        actions.UI.Disable();
        keyHint.alpha = 0f;
    }

    private void OnDestroy()
    {
        actions?.Dispose();
    }

    private void OnTogglePressed(InputAction.CallbackContext context)
    {
        if (Time.timeScale == 0f) return;   // The altar, the chest and the shop cover the bar

        isPinned = !isPinned;
        UpdateVisibility(0f);
    }

    private void OnHoverChanged() => UpdateVisibility(foldDelay);

    private void UpdateVisibility(float delay)
    {
        pendingFold?.Kill();

        if (isPinned || IsHovered)
            bar.Unfold();
        else
            pendingFold = DOVirtual.DelayedCall(delay, bar.Fold).SetLink(gameObject);
    }
}