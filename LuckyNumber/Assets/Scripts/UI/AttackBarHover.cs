using System;
using DG.Tweening;
using UnityEngine;

// Keeps an attack bar unfolded while any of its hover areas is pointed at
public class AttackBarHover : MonoBehaviour
{
    [SerializeField] private AttackBar bar;
    [SerializeField] private HoverTrigger[] hoverAreas;
    [Tooltip("Seconds without hover before folding, so that moving between pieces keeps the bar open.")]
    [SerializeField, Min(0f)] private float foldDelay = 0.1f;

    private Tween pendingFold;

    private void OnEnable()
    {
        foreach (HoverTrigger area in hoverAreas)
            area.HoverChanged += UpdateVisibility;
    }

    private void OnDisable()
    {
        foreach (HoverTrigger area in hoverAreas)
            area.HoverChanged -= UpdateVisibility;
    }

    private void UpdateVisibility()
    {
        pendingFold?.Kill();

        if (Array.Exists(hoverAreas, area => area.IsHovered))
            bar.Unfold();
        else
            pendingFold = DOVirtual.DelayedCall(foldDelay, bar.Fold).SetLink(gameObject);
    }
}
